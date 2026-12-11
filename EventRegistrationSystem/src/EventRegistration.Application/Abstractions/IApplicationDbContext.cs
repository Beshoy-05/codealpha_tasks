using EventRegistration.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<Event> Events { get; }
    DbSet<Registration> Registrations { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    bool IsUniqueConstraintViolation(DbUpdateException exception);
}
