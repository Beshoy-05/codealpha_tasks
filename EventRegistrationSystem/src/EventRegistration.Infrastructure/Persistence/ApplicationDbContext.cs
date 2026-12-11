using EventRegistration.Application.Abstractions;
using EventRegistration.Domain.Entities;
using EventRegistration.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        if (exception.InnerException is SqlException sqlException)
        {
            return sqlException.Number is 2601 or 2627;
        }

        // Support SQLite relational provider used in automated tests (SQLITE_CONSTRAINT_UNIQUE / error code 19)
        var innerMessage = exception.InnerException?.Message;
        return innerMessage is not null &&
               innerMessage.Contains("UNIQUE constraint failed", StringComparison.OrdinalIgnoreCase);
    }
}
