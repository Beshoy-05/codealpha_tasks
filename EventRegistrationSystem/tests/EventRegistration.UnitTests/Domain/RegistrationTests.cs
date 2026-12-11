using EventRegistration.Domain.Entities;
using EventRegistration.Domain.Exceptions;

namespace EventRegistration.UnitTests.Domain;

public sealed class RegistrationTests
{
    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var eventId = Guid.NewGuid();

        var registration = Registration.Create("user-123", eventId);

        Assert.NotEqual(Guid.Empty, registration.Id);
        Assert.Equal("user-123", registration.UserId);
        Assert.Equal(eventId, registration.EventId);
        Assert.True(registration.IsOwnedBy("user-123"));
        Assert.False(registration.IsOwnedBy("user-456"));
    }

    [Fact]
    public void Create_WithEmptyUserId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Registration.Create("   ", Guid.NewGuid()));
    }

    [Fact]
    public void Create_WithEmptyEventId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Registration.Create("user-123", Guid.Empty));
    }
}
