using MediatR;

namespace JobBoard.Application.Features.JobApplications.ApplyToJob;

public sealed record ApplyToJobCommand(
    int JobId,
    int? ResumeId,
    string? CoverLetter) : IRequest<JobApplicationDto>;
