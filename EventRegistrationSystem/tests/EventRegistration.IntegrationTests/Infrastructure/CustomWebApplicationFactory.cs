using EventRegistration.Domain.Constants;
using EventRegistration.Domain.Entities;
using EventRegistration.Infrastructure.Identity;
using EventRegistration.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EventRegistration.IntegrationTests.Infrastructure;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public Guid SeededEventId { get; private set; }
    public Guid SecondSeededEventId { get; private set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=(localdb)\\MSSQLLocalDB;Database=UnusedInMemoryTestDb;Trusted_Connection=True;");
        builder.UseSetting("JwtSettings:SecretKey", "IntegrationTestOnlySigningKey_MustBeAtLeast32CharsLong_2026!");
        builder.UseSetting("JwtSettings:Issuer", "EventRegistration.API.Tests");
        builder.UseSetting("JwtSettings:Audience", "EventRegistration.Client.Tests");
        builder.UseSetting("JwtSettings:ExpirationMinutes", "60");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { Roles.User, Roles.Admin })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var event1 = Event.Create(
            title: "Integration Summit 2027",
            description: "End-to-end API testing conference.",
            location: "Cairo Convention Center",
            startDate: DateTime.UtcNow.AddDays(10),
            endDate: DateTime.UtcNow.AddDays(10).AddHours(6));

        var event2 = Event.Create(
            title: "EF Core Deep Dive",
            description: "Relational modeling and query optimization.",
            location: "Online",
            startDate: DateTime.UtcNow.AddDays(20),
            endDate: DateTime.UtcNow.AddDays(20).AddHours(4));

        dbContext.Events.AddRange(event1, event2);
        await dbContext.SaveChangesAsync();

        SeededEventId = event1.Id;
        SecondSeededEventId = event2.Id;
    }

    public async Task<string> CreateAdminAndGetTokenAsync(string email, string password)
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var jwtGenerator = scope.ServiceProvider.GetRequiredService<IJwtTokenGenerator>();

        var admin = new ApplicationUser
        {
            FullName = "System Admin",
            Email = email,
            UserName = email
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Failed to create test admin user.");
        }

        await userManager.AddToRoleAsync(admin, Roles.Admin);
        var roles = await userManager.GetRolesAsync(admin);
        var (token, _) = jwtGenerator.GenerateToken(admin, roles);
        return token;
    }

    public new async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        await base.DisposeAsync();
    }
}
