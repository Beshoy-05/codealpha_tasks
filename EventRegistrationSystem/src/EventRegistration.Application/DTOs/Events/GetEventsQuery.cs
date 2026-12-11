namespace EventRegistration.Application.DTOs.Events;

public sealed record GetEventsQuery(
    int PageNumber = 1,
    int PageSize = 10);
