using JobBoard.Application.Features.Jobs.Command.CreateJob;
using JobBoard.Application.Features.Jobs.Queries.GetJobs;
using JobBoard.Application.Features.Jobs.Queries.GetAllCandidadtesForSpecificJob;
using JobBoard.Application.Features.Jobs.Queries.GetAllJobs;
using JobBoard.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class JobController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllJobs(
        [FromQuery] GetAllJobsQuery query,
        CancellationToken cancellationToken)
    {
        var jobs = await mediator.Send(query, cancellationToken);
        return Ok(jobs);
    }

    [Authorize(Roles = Roles.Employer)]
    [HttpPost]
    public async Task<IActionResult> CreateJob(CreateJobCommand command, CancellationToken cancellationToken)
    {
        var jobId = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetJob), new { jobId }, new { id = jobId });
    }

    [HttpGet("{jobId:int}")]
    public async Task<IActionResult> GetJob(int jobId, CancellationToken cancellationToken)
    {
        var job = await mediator.Send(new GetJobQuery(jobId), cancellationToken);
        return Ok(job);
    }

    [Authorize(Roles = Roles.Employer)]
    [HttpGet("{jobId:int}/candidates")]
    public async Task<IActionResult> GetJobCandidates(int jobId, CancellationToken cancellationToken)
    {
        var candidates = await mediator.Send(
            new GetAllCandidadtesForSpecificJobQuery(jobId),
            cancellationToken);
        return Ok(candidates);
    }
}
