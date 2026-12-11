using EventRegistration.Domain.Constants;
using EventRegistration.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EventRegistration.Infrastructure.Persistence;

public sealed class DatabaseSeeder
{
    private readonly ApplicationDbContext _dbContext;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ApplicationDbContext dbContext,
        RoleManager<IdentityRole> roleManager,
        ILogger<DatabaseSeeder> logger)
    {
        _dbContext = dbContext;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync();
        await SeedSampleEventsAsync(cancellationToken);
    }

    private async Task SeedRolesAsync()
    {
        string[] defaultRoles = [Roles.User, Roles.Admin];

        foreach (var role in defaultRoles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
                _logger.LogInformation("Seeded role '{Role}'.", role);
            }
        }
    }

    private async Task SeedSampleEventsAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.Events.AnyAsync(cancellationToken))
        {
            return;
        }

        var baseDate = DateTime.UtcNow.Date.AddDays(14);

        var sampleEvents = new[]
        {
            Event.Create(
                title: ".NET 10 Architecture Summit",
                description: "A full-day technical conference exploring Pragmatic Clean Architecture, EF Core performance, and cloud-native ASP.NET Core.",
                location: "Cairo Tech Hub - Hall A",
                startDate: baseDate.AddHours(9),
                endDate: baseDate.AddHours(17)),
            Event.Create(
                title: "SQL Server Indexing & Query Tuning Workshop",
                description: "Hands-on workshop covering execution plans, composite indexes, concurrency control, and avoiding N+1 queries.",
                location: "Online (Live Stream)",
                startDate: baseDate.AddDays(7).AddHours(14),
                endDate: baseDate.AddDays(7).AddHours(18)),
            Event.Create(
                title: "Modern API Security with ASP.NET Core Identity & JWT",
                description: "Deep dive into authentication flows, token validation, role-based authorization, and secret management.",
                location: "Alexandria Innovation Center",
                startDate: baseDate.AddDays(14).AddHours(10),
                endDate: baseDate.AddDays(14).AddHours(15))
        };

        _dbContext.Events.AddRange(sampleEvents);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} initial sample events.", sampleEvents.Length);
    }
}
