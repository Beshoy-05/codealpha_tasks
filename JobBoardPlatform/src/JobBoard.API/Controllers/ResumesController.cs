using JobBoard.Application.Common.Models;
using JobBoard.Application.Features.Resumes.DeleteResume;
using JobBoard.Application.Features.Resumes.DownloadResume;
using JobBoard.Application.Features.Resumes.GetMyResumes;
using JobBoard.Application.Features.Resumes.UploadResume;
using JobBoard.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ResumesController(IMediator mediator) : ControllerBase
{
    private const long MaxMultipartRequestBytes = 2 * 1024 * 1024 + 65_536;

    [Authorize(Roles = Roles.Candidate)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxMultipartRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxMultipartRequestBytes)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var command = new UploadResumeCommand(
            new FileUpload(stream, file.FileName, file.ContentType, file.Length));

        var resume = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Download), new { id = resume.Id }, resume);
    }

    [Authorize(Roles = Roles.Candidate)]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyResumes(CancellationToken cancellationToken)
    {
        var resumes = await mediator.Send(new GetMyResumesQuery(), cancellationToken);
        return Ok(resumes);
    }

    [Authorize(Roles = $"{Roles.Candidate},{Roles.Employer}")]
    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DownloadResumeQuery(id), cancellationToken);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(result.Content, result.ContentType, result.FileName);
    }

    [Authorize(Roles = Roles.Candidate)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteResumeCommand(id), cancellationToken);
        return NoContent();
    }
}
