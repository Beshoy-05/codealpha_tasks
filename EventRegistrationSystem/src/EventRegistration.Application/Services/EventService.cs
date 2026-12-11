using EventRegistration.Application.Abstractions;
using EventRegistration.Application.Common.Exceptions;
using EventRegistration.Application.Common.Models;
using EventRegistration.Application.Common.Validation;
using EventRegistration.Application.DTOs.Events;
using EventRegistration.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Application.Services;

public sealed class EventService : IEventService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IValidator<GetEventsQuery> _getEventsValidator;
    private readonly IValidator<CreateEventRequest> _createEventValidator;

    public EventService(
        IApplicationDbContext dbContext,
        IValidator<GetEventsQuery> getEventsValidator,
        IValidator<CreateEventRequest> createEventValidator)
    {
        _dbContext = dbContext;
        _getEventsValidator = getEventsValidator;
        _createEventValidator = createEventValidator;
    }

    public async Task<PagedResult<EventSummaryDto>> GetEventsAsync(
        GetEventsQuery query,
        CancellationToken cancellationToken = default)
    {
        await _getEventsValidator.ValidateRequestAsync(query, cancellationToken);

        var eventsQuery = _dbContext.Events.AsNoTracking();

        var totalCount = await eventsQuery.CountAsync(cancellationToken);

        var items = await eventsQuery
            .OrderBy(e => e.StartDate)
            .ThenBy(e => e.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(e => new EventSummaryDto(
                e.Id,
                e.Title,
                e.Location,
                e.StartDate,
                e.EndDate))
            .ToListAsync(cancellationToken);

        return new PagedResult<EventSummaryDto>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public async Task<EventDetailDto> GetEventByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ev = await _dbContext.Events
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EventDetailDto(
                e.Id,
                e.Title,
                e.Description,
                e.Location,
                e.StartDate,
                e.EndDate,
                e.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (ev is null)
        {
            throw new NotFoundException($"Event with ID '{id}' was not found.");
        }

        return ev;
    }

    public async Task<EventDetailDto> CreateEventAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createEventValidator.ValidateRequestAsync(request, cancellationToken);

        var ev = Event.Create(
            request.Title,
            request.Description,
            request.Location,
            request.StartDate,
            request.EndDate);

        _dbContext.Events.Add(ev);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new EventDetailDto(
            ev.Id,
            ev.Title,
            ev.Description,
            ev.Location,
            ev.StartDate,
            ev.EndDate,
            ev.CreatedAt);
    }
}
