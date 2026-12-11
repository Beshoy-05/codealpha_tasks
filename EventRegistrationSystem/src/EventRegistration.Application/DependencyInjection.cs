using EventRegistration.Application.Abstractions;
using EventRegistration.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EventRegistration.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IRegistrationService, RegistrationService>();

        return services;
    }
}
