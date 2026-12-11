namespace EventRegistration.Application.DTOs.Events;

public sealed record EventDetailDto(
    Guid Id,
    string Title,
    string Description,
    string Location,
    DateTime StartDate,
    DateTime EndDate,
    DateTime CreatedAt);
