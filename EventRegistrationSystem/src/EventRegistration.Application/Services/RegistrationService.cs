using EventRegistration.Application.Abstractions;
using EventRegistration.Application.Common.Exceptions;
using EventRegistration.Application.Common.Validation;
using EventRegistration.Application.DTOs.Registrations;
using EventRegistration.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Application.Services;

public sealed class RegistrationService : IRegistrationService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IValidator<CreateRegistrationRequest> _createRegistrationValidator;

    public RegistrationService(
        IApplicationDbContext dbContext,
        IValidator<CreateRegistrationRequest> createRegistrationValidator)
    {
        _dbContext = dbContext;
        _createRegistrationValidator = createRegistrationValidator;
    }

    public async Task<RegistrationDto> RegisterForEventAsync(
        CreateRegistrationRequest request,
        string userId,
        CancellationToken cancellationToken = default)
    {
        await _createRegistrationValidator.ValidateRequestAsync(request, cancellationToken);

        var targetEvent = await _dbContext.Events
            .AsNoTracking()
            .Where(e => e.Id == request.EventId)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.Location,
                e.StartDate,
                e.EndDate
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (targetEvent is null)
        {
            throw new NotFoundException($"Event with ID '{request.EventId}' was not found.");
        }

        var alreadyRegistered = await _dbContext.Registrations
            .AsNoTracking()
            .AnyAsync(r => r.UserId == userId && r.EventId == request.EventId, cancellationToken);

        if (alreadyRegistered)
        {
            throw new ConflictException("You are already registered for this event.");
        }

        var registration = Registration.Create(userId, request.EventId);
        _dbContext.Registrations.Add(registration);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (_dbContext.IsUniqueConstraintViolation(ex))
        {
            throw new ConflictException("You are already registered for this event.");
        }

        return new RegistrationDto(
            registration.Id,
            targetEvent.Id,
            targetEvent.Title,
            targetEvent.Location,
            targetEvent.StartDate,
            targetEvent.EndDate,
            registration.RegistrationDate);
    }

    public async Task<IReadOnlyList<RegistrationDto>> GetMyRegistrationsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Registrations
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.RegistrationDate)
            .Select(r => new RegistrationDto(
                r.Id,
                r.EventId,
                r.Event.Title,
                r.Event.Location,
                r.Event.StartDate,
                r.Event.EndDate,
                r.RegistrationDate))
            .ToListAsync(cancellationToken);
    }

    public async Task<RegistrationDto> GetRegistrationByIdAsync(
        Guid registrationId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var registration = await _dbContext.Registrations
            .AsNoTracking()
            .Where(r => r.Id == registrationId)
            .Select(r => new
            {
                r.UserId,
                Dto = new RegistrationDto(
                    r.Id,
                    r.EventId,
                    r.Event.Title,
                    r.Event.Location,
                    r.Event.StartDate,
                    r.Event.EndDate,
                    r.RegistrationDate)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (registration is null)
        {
            throw new NotFoundException($"Registration with ID '{registrationId}' was not found.");
        }

        if (!string.Equals(registration.UserId, userId, StringComparison.Ordinal))
        {
            throw new ForbiddenException("You do not have permission to view this registration.");
        }

        return registration.Dto;
    }

    public async Task CancelRegistrationAsync(
        Guid registrationId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var registration = await _dbContext.Registrations
            .FirstOrDefaultAsync(r => r.Id == registrationId, cancellationToken);

        if (registration is null)
        {
            throw new NotFoundException($"Registration with ID '{registrationId}' was not found.");
        }

        if (!registration.IsOwnedBy(userId))
        {
            throw new ForbiddenException("You do not have permission to cancel this registration.");
        }

        _dbContext.Registrations.Remove(registration);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
