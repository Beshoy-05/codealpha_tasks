using EventRegistration.Application.Common.Models;
using EventRegistration.Application.DTOs.Events;

namespace EventRegistration.Application.Abstractions;

public interface IEventService
{
    Task<PagedResult<EventSummaryDto>> GetEventsAsync(GetEventsQuery query, CancellationToken cancellationToken = default);
    Task<EventDetailDto> GetEventByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<EventDetailDto> CreateEventAsync(CreateEventRequest request, CancellationToken cancellationToken = default);
}
