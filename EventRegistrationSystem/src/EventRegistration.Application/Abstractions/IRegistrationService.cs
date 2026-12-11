using EventRegistration.Application.DTOs.Registrations;

namespace EventRegistration.Application.Abstractions;

public interface IRegistrationService
{
    Task<RegistrationDto> RegisterForEventAsync(CreateRegistrationRequest request, string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegistrationDto>> GetMyRegistrationsAsync(string userId, CancellationToken cancellationToken = default);
    Task<RegistrationDto> GetRegistrationByIdAsync(Guid registrationId, string userId, CancellationToken cancellationToken = default);
    Task CancelRegistrationAsync(Guid registrationId, string userId, CancellationToken cancellationToken = default);
}
