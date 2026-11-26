using JobBoard.Application.Features.JobApplications.ApplyToJob;
using JobBoard.Application.Features.JobApplications.GetMyApplications;
using JobBoard.Application.Features.JobApplications.ModifinigCandidateAppStatus;
using JobBoard.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class JobApplicationsController(IMediator mediator) : ControllerBase
{
    [Authorize(Roles = Roles.Candidate)]
    [HttpPost]
    public async Task<IActionResult> Apply(ApplyToJobCommand command, CancellationToken cancellationToken)
    {
        var application = await mediator.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, application);
    }

    [Authorize(Roles = Roles.Candidate)]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyApplications(
        [FromQuery] GetMyApplicationsQuery query,
        CancellationToken cancellationToken)
    {
        var applications = await mediator.Send(query, cancellationToken);
        return Ok(applications);
    }

    [Authorize(Roles = Roles.Employer)]
    [HttpPatch("status")]
    public async Task<IActionResult> UpdateStatus(
        ApplicationStatusOfCandidateCommand command,
        CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }
}
