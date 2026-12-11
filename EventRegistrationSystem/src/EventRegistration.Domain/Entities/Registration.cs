using EventRegistration.Domain.Exceptions;

namespace EventRegistration.Domain.Entities;

public class Registration
{
    private Registration()
    {
    }

    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public Guid EventId { get; private set; }
    public DateTime RegistrationDate { get; private set; }

    public Event Event { get; private set; } = null!;

    public static Registration Create(string userId, Guid eventId, DateTime? registrationDate = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new DomainException("User identifier is required for registration.");
        }

        if (eventId == Guid.Empty)
        {
            throw new DomainException("A valid event identifier is required for registration.");
        }

        return new Registration
        {
            Id = Guid.NewGuid(),
            UserId = userId.Trim(),
            EventId = eventId,
            RegistrationDate = registrationDate.HasValue
                ? DateTime.SpecifyKind(registrationDate.Value, DateTimeKind.Utc)
                : DateTime.UtcNow
        };
    }

    public bool IsOwnedBy(string userId) =>
        !string.IsNullOrWhiteSpace(userId) &&
        string.Equals(UserId, userId, StringComparison.Ordinal);
}
