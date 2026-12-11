using EventRegistration.API.Extensions;
using EventRegistration.Application.Abstractions;
using EventRegistration.Application.DTOs.Registrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistration.API.Controllers;

[ApiController]
[Route("api/registrations")]
[Authorize]
public sealed class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RegistrationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegistrationDto>> Register(
        [FromBody] CreateRegistrationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetRequiredUserId();
        var registration = await _registrationService.RegisterForEventAsync(request, userId, cancellationToken);

        return CreatedAtAction(
            nameof(GetRegistrationById),
            new { id = registration.Id },
            registration);
    }

    [HttpGet("my-registrations")]
    [ProducesResponseType(typeof(IReadOnlyList<RegistrationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<RegistrationDto>>> GetMyRegistrations(
        CancellationToken cancellationToken)
    {
        var userId = User.GetRequiredUserId();
        var registrations = await _registrationService.GetMyRegistrationsAsync(userId, cancellationToken);
        return Ok(registrations);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RegistrationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegistrationDto>> GetRegistrationById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetRequiredUserId();
        var registration = await _registrationService.GetRegistrationByIdAsync(id, userId, cancellationToken);
        return Ok(registration);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelRegistration(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetRequiredUserId();
        await _registrationService.CancelRegistrationAsync(id, userId, cancellationToken);
        return NoContent();
    }
}
