namespace EventRegistration.Application.DTOs.Registrations;

public sealed record RegistrationDto(
    Guid Id,
    Guid EventId,
    string EventTitle,
    string EventLocation,
    DateTime EventStartDate,
    DateTime EventEndDate,
    DateTime RegistrationDate);
