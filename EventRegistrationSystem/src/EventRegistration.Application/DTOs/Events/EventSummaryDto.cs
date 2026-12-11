namespace EventRegistration.Application.DTOs.Events;

public sealed record EventSummaryDto(
    Guid Id,
    string Title,
    string Location,
    DateTime StartDate,
    DateTime EndDate);
