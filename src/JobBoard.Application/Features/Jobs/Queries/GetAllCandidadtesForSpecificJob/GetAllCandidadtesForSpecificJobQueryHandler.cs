using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Jobs.Queries.GetAllCandidadtesForSpecificJob;

public sealed class GetAllCandidadtesForSpecificJobQueryHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<GetAllCandidadtesForSpecificJobQuery, List<CandidateDto>>
{
    public async Task<List<CandidateDto>> Handle(
        GetAllCandidadtesForSpecificJobQuery request,
        CancellationToken cancellationToken)
    {
        var job = await dbContext.Jobs
            .AsNoTracking()
            .Where(j => j.Id == request.JobId)
            .Select(j => new { j.EmployerId })
            .FirstOrDefaultAsync(cancellationToken);

        if (job is null)
        {
            throw new JobNotFoundException(request.JobId);
        }

        if (job.EmployerId != currentUser.UserId)
        {
            throw new ForbiddenAccessException("You are not authorized to view candidates for this job.");
        }

        return await dbContext.JobApplications
            .AsNoTracking()
            .Where(a => a.JobId == request.JobId)
            .OrderByDescending(a => a.AppliedAt)
            .Select(a => new CandidateDto
            {
                ApplicationId = a.Id,
                UserId = a.Candidate.UserId,
                FullName = a.Candidate.User.FullName,
                Email = a.Candidate.User.Email!,
                Headline = a.Candidate.Headline,
                Location = a.Candidate.Location,
                ResumeId = a.ResumeId,
                CoverLetter = a.CoverLetter,
                Status = a.Status,
                AppliedAt = a.AppliedAt
            })
            .ToListAsync(cancellationToken);
    }
}
