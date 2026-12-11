namespace EventRegistration.Application.DTOs.Events;

public sealed record CreateEventRequest(
    string Title,
    string Description,
    string Location,
    DateTime StartDate,
    DateTime EndDate);
