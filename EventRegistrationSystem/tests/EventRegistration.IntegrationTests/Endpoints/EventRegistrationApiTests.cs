using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EventRegistration.Application.Common.Models;
using EventRegistration.Application.DTOs.Auth;
using EventRegistration.Application.DTOs.Events;
using EventRegistration.Application.DTOs.Registrations;
using EventRegistration.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistration.IntegrationTests.Endpoints;

public sealed class EventRegistrationApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public EventRegistrationApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private async Task<AuthResponse> RegisterAndAuthenticateClientAsync(HttpClient client, string fullName, string email)
    {
        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(fullName, email, "StrongPass1!"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth.AccessToken));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        return auth;
    }

    [Fact]
    public async Task GetEvents_ReturnsPaginatedEvents()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/events?pageNumber=1&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paged = await response.Content.ReadFromJsonAsync<PagedResult<EventSummaryDto>>();
        Assert.NotNull(paged);
        Assert.Single(paged.Items);
        Assert.True(paged.TotalCount >= 2);
        Assert.True(paged.HasNextPage);
    }

    [Fact]
    public async Task GetEventById_WhenNonexistent_ReturnsNotFoundProblemDetails()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync($"/api/events/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(404, problem.Status);
    }

    [Fact]
    public async Task RegisterForEvent_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/registrations",
            new CreateRegistrationRequest(_factory.SeededEventId));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task RegisterForEvent_WhenAuthenticatedAndEventExists_ReturnsCreated()
    {
        using var client = _factory.CreateClient();
        await RegisterAndAuthenticateClientAsync(client, "Alice Tester", $"alice-{Guid.NewGuid():N}@example.com");

        var response = await client.PostAsJsonAsync(
            "/api/registrations",
            new CreateRegistrationRequest(_factory.SeededEventId));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var registration = await response.Content.ReadFromJsonAsync<RegistrationDto>();
        Assert.NotNull(registration);
        Assert.Equal(_factory.SeededEventId, registration.EventId);
        Assert.Equal("Integration Summit 2027", registration.EventTitle);
    }

    [Fact]
    public async Task RegisterForEvent_WhenDuplicate_ReturnsConflictProblemDetails()
    {
        using var client = _factory.CreateClient();
        await RegisterAndAuthenticateClientAsync(client, "Duplicate Tester", $"dup-{Guid.NewGuid():N}@example.com");

        var firstResponse = await client.PostAsJsonAsync(
            "/api/registrations",
            new CreateRegistrationRequest(_factory.SeededEventId));
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondResponse = await client.PostAsJsonAsync(
            "/api/registrations",
            new CreateRegistrationRequest(_factory.SeededEventId));

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
        Assert.Equal("application/problem+json", secondResponse.Content.Headers.ContentType?.MediaType);

        var problem = await secondResponse.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(409, problem.Status);
    }

    [Fact]
    public async Task RegisterForEvent_WhenEventDoesNotExist_ReturnsNotFoundProblemDetails()
    {
        using var client = _factory.CreateClient();
        await RegisterAndAuthenticateClientAsync(client, "Missing Event Tester", $"missing-{Guid.NewGuid():N}@example.com");

        var response = await client.PostAsJsonAsync(
            "/api/registrations",
            new CreateRegistrationRequest(Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetRegistrationById_WhenOwnedByAnotherUser_ReturnsForbidden()
    {
        using var ownerClient = _factory.CreateClient();
        using var otherClient = _factory.CreateClient();

        await RegisterAndAuthenticateClientAsync(ownerClient, "Owner User", $"owner-{Guid.NewGuid():N}@example.com");
        await RegisterAndAuthenticateClientAsync(otherClient, "Other User", $"other-{Guid.NewGuid():N}@example.com");

        var createResponse = await ownerClient.PostAsJsonAsync(
            "/api/registrations",
            new CreateRegistrationRequest(_factory.SeededEventId));
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<RegistrationDto>();
        Assert.NotNull(created);

        // Owner can view their own registration
        var ownerGet = await ownerClient.GetAsync($"/api/registrations/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, ownerGet.StatusCode);

        // Another user must be forbidden from viewing it
        var otherGet = await otherClient.GetAsync($"/api/registrations/{created.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, otherGet.StatusCode);
        Assert.Equal("application/problem+json", otherGet.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CancelRegistration_WhenOwnedByUser_ReturnsNoContent_AndBlocksOtherUsers()
    {
        using var ownerClient = _factory.CreateClient();
        using var otherClient = _factory.CreateClient();

        await RegisterAndAuthenticateClientAsync(ownerClient, "Cancel Owner", $"cancel-owner-{Guid.NewGuid():N}@example.com");
        await RegisterAndAuthenticateClientAsync(otherClient, "Cancel Intruder", $"cancel-other-{Guid.NewGuid():N}@example.com");

        var createResponse = await ownerClient.PostAsJsonAsync(
            "/api/registrations",
            new CreateRegistrationRequest(_factory.SecondSeededEventId));
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<RegistrationDto>();
        Assert.NotNull(created);

        // Other user cannot cancel owner's registration
        var intruderDelete = await otherClient.DeleteAsync($"/api/registrations/{created.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, intruderDelete.StatusCode);

        // Owner can cancel their own registration
        var ownerDelete = await ownerClient.DeleteAsync($"/api/registrations/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, ownerDelete.StatusCode);

        // Verify registration is no longer returned in my-registrations
        var myRegs = await ownerClient.GetFromJsonAsync<List<RegistrationDto>>("/api/registrations/my-registrations");
        Assert.NotNull(myRegs);
        Assert.DoesNotContain(myRegs, r => r.Id == created.Id);
    }

    [Fact]
    public async Task Login_WithValidAndInvalidCredentials_BehavesCorrectly()
    {
        using var client = _factory.CreateClient();
        var email = $"login-{Guid.NewGuid():N}@example.com";
        await RegisterAndAuthenticateClientAsync(client, "Login User", email);

        client.DefaultRequestHeaders.Authorization = null;

        var badLogin = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "WrongPass1!"));
        Assert.Equal(HttpStatusCode.Unauthorized, badLogin.StatusCode);

        var goodLogin = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "StrongPass1!"));
        Assert.Equal(HttpStatusCode.OK, goodLogin.StatusCode);
        var auth = await goodLogin.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        Assert.Equal(email, auth.Email);
    }

    [Fact]
    public async Task CreateEvent_RequiresAdminRole_AndValidatesDates()
    {
        using var userClient = _factory.CreateClient();
        await RegisterAndAuthenticateClientAsync(userClient, "Regular User", $"regular-{Guid.NewGuid():N}@example.com");

        var validEvent = new CreateEventRequest(
            "Admin Only Event",
            "Created by admin",
            "Cairo",
            DateTime.UtcNow.AddDays(30),
            DateTime.UtcNow.AddDays(30).AddHours(3));

        var userAttempt = await userClient.PostAsJsonAsync("/api/events", validEvent);
        Assert.Equal(HttpStatusCode.Forbidden, userAttempt.StatusCode);

        using var adminClient = _factory.CreateClient();
        var adminToken = await _factory.CreateAdminAndGetTokenAsync($"admin-{Guid.NewGuid():N}@example.com", "AdminPass1!");
        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var invalidEvent = validEvent with { EndDate = validEvent.StartDate.AddHours(-1) };
        var invalidAttempt = await adminClient.PostAsJsonAsync("/api/events", invalidEvent);
        Assert.Equal(HttpStatusCode.BadRequest, invalidAttempt.StatusCode);

        var validAttempt = await adminClient.PostAsJsonAsync("/api/events", validEvent);
        Assert.Equal(HttpStatusCode.Created, validAttempt.StatusCode);
    }
}
