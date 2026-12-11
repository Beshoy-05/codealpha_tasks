using EventRegistration.Application.Common.Exceptions;
using EventRegistration.Application.DTOs.Registrations;
using EventRegistration.Application.Services;
using EventRegistration.Application.Validators;
using EventRegistration.Domain.Entities;
using EventRegistration.UnitTests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.UnitTests.Application;

public sealed class RegistrationServiceTests
{
    [Fact]
    public async Task RegisterForEventAsync_WhenEventExistsAndNotRegistered_CreatesRegistration()
    {
        using var db = new SqliteTestDbContextFactory();
        var user = await db.SeedUserAsync("user-1", "alice@example.com", "Alice");

        var ev = Event.Create(
            "Cloud Workshop",
            "Learn cloud patterns",
            "Online",
            DateTime.UtcNow.AddDays(5),
            DateTime.UtcNow.AddDays(5).AddHours(3));
        db.Context.Events.Add(ev);
        await db.Context.SaveChangesAsync();

        var service = new RegistrationService(db.Context, new CreateRegistrationRequestValidator());

        var result = await service.RegisterForEventAsync(new CreateRegistrationRequest(ev.Id), user.Id);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(ev.Id, result.EventId);
        Assert.Equal("Cloud Workshop", result.EventTitle);
        Assert.Equal(1, await db.Context.Registrations.CountAsync());
    }

    [Fact]
    public async Task RegisterForEventAsync_WhenAlreadyRegistered_ThrowsConflictException()
    {
        using var db = new SqliteTestDbContextFactory();
        var user = await db.SeedUserAsync("user-1", "alice@example.com", "Alice");

        var ev = Event.Create(
            "Cloud Workshop",
            "Learn cloud patterns",
            "Online",
            DateTime.UtcNow.AddDays(5),
            DateTime.UtcNow.AddDays(5).AddHours(3));
        db.Context.Events.Add(ev);
        await db.Context.SaveChangesAsync();

        var service = new RegistrationService(db.Context, new CreateRegistrationRequestValidator());
        await service.RegisterForEventAsync(new CreateRegistrationRequest(ev.Id), user.Id);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.RegisterForEventAsync(new CreateRegistrationRequest(ev.Id), user.Id));
    }

    [Fact]
    public async Task RegisterForEventAsync_WhenEventDoesNotExist_ThrowsNotFoundException()
    {
        using var db = new SqliteTestDbContextFactory();
        var user = await db.SeedUserAsync("user-1", "alice@example.com", "Alice");

        var service = new RegistrationService(db.Context, new CreateRegistrationRequestValidator());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.RegisterForEventAsync(new CreateRegistrationRequest(Guid.NewGuid()), user.Id));
    }

    [Fact]
    public async Task RegisterForEventAsync_WhenEventIdIsEmpty_ThrowsRequestValidationException()
    {
        using var db = new SqliteTestDbContextFactory();
        var service = new RegistrationService(db.Context, new CreateRegistrationRequestValidator());

        await Assert.ThrowsAsync<RequestValidationException>(() =>
            service.RegisterForEventAsync(new CreateRegistrationRequest(Guid.Empty), "user-1"));
    }

    [Fact]
    public async Task GetRegistrationByIdAsync_WhenRequestedByDifferentUser_ThrowsForbiddenException()
    {
        using var db = new SqliteTestDbContextFactory();
        var owner = await db.SeedUserAsync("user-1", "alice@example.com", "Alice");
        var otherUser = await db.SeedUserAsync("user-2", "bob@example.com", "Bob");

        var ev = Event.Create(
            "Security Summit",
            "API Security",
            "Cairo",
            DateTime.UtcNow.AddDays(10),
            DateTime.UtcNow.AddDays(10).AddHours(4));
        db.Context.Events.Add(ev);
        await db.Context.SaveChangesAsync();

        var service = new RegistrationService(db.Context, new CreateRegistrationRequestValidator());
        var created = await service.RegisterForEventAsync(new CreateRegistrationRequest(ev.Id), owner.Id);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.GetRegistrationByIdAsync(created.Id, otherUser.Id));
    }

    [Fact]
    public async Task CancelRegistrationAsync_WhenOwnedByUser_RemovesRegistration()
    {
        using var db = new SqliteTestDbContextFactory();
        var owner = await db.SeedUserAsync("user-1", "alice@example.com", "Alice");

        var ev = Event.Create(
            "Security Summit",
            "API Security",
            "Cairo",
            DateTime.UtcNow.AddDays(10),
            DateTime.UtcNow.AddDays(10).AddHours(4));
        db.Context.Events.Add(ev);
        await db.Context.SaveChangesAsync();

        var service = new RegistrationService(db.Context, new CreateRegistrationRequestValidator());
        var created = await service.RegisterForEventAsync(new CreateRegistrationRequest(ev.Id), owner.Id);

        await service.CancelRegistrationAsync(created.Id, owner.Id);

        Assert.Equal(0, await db.Context.Registrations.CountAsync());
    }

    [Fact]
    public async Task CancelRegistrationAsync_WhenOwnedByAnotherUser_ThrowsForbiddenException()
    {
        using var db = new SqliteTestDbContextFactory();
        var owner = await db.SeedUserAsync("user-1", "alice@example.com", "Alice");
        var otherUser = await db.SeedUserAsync("user-2", "bob@example.com", "Bob");

        var ev = Event.Create(
            "Security Summit",
            "API Security",
            "Cairo",
            DateTime.UtcNow.AddDays(10),
            DateTime.UtcNow.AddDays(10).AddHours(4));
        db.Context.Events.Add(ev);
        await db.Context.SaveChangesAsync();

        var service = new RegistrationService(db.Context, new CreateRegistrationRequestValidator());
        var created = await service.RegisterForEventAsync(new CreateRegistrationRequest(ev.Id), owner.Id);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.CancelRegistrationAsync(created.Id, otherUser.Id));

        Assert.Equal(1, await db.Context.Registrations.CountAsync());
    }
}
