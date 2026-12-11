using EventRegistration.Domain.Exceptions;

namespace EventRegistration.Domain.Entities;

public class Event
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int LocationMaxLength = 300;

    private readonly List<Registration> _registrations = [];

    private Event()
    {
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<Registration> Registrations => _registrations.AsReadOnly();

    public static Event Create(
        string title,
        string description,
        string location,
        DateTime startDate,
        DateTime endDate,
        Guid? id = null,
        DateTime? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Event title is required.");
        }

        if (title.Trim().Length > TitleMaxLength)
        {
            throw new DomainException($"Event title cannot exceed {TitleMaxLength} characters.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("Event description is required.");
        }

        if (description.Trim().Length > DescriptionMaxLength)
        {
            throw new DomainException($"Event description cannot exceed {DescriptionMaxLength} characters.");
        }

        if (string.IsNullOrWhiteSpace(location))
        {
            throw new DomainException("Event location is required.");
        }

        if (location.Trim().Length > LocationMaxLength)
        {
            throw new DomainException($"Event location cannot exceed {LocationMaxLength} characters.");
        }

        if (startDate == default)
        {
            throw new DomainException("Event start date is required.");
        }

        if (endDate == default)
        {
            throw new DomainException("Event end date is required.");
        }

        var normalizedStart = NormalizeToUtc(startDate);
        var normalizedEnd = NormalizeToUtc(endDate);

        if (normalizedEnd <= normalizedStart)
        {
            throw new DomainException("Event end date must be after the start date.");
        }

        return new Event
        {
            Id = id ?? Guid.NewGuid(),
            Title = title.Trim(),
            Description = description.Trim(),
            Location = location.Trim(),
            StartDate = normalizedStart,
            EndDate = normalizedEnd,
            CreatedAt = createdAt.HasValue ? NormalizeToUtc(createdAt.Value) : DateTime.UtcNow
        };
    }

    private static DateTime NormalizeToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
