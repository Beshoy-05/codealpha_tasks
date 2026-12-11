using JobBoard.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Resumes.GetMyResumes;

public sealed class GetMyResumesQueryHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<GetMyResumesQuery, List<ResumeDto>>
{
    public async Task<List<ResumeDto>> Handle(
        GetMyResumesQuery request,
        CancellationToken cancellationToken)
    {
        var candidateId = currentUser.UserId;

        return await dbContext.Resumes
            .AsNoTracking()
            .Where(r => r.CandidateId == candidateId)
            .OrderByDescending(r => r.UploadedAt)
            .Select(r => new ResumeDto
            {
                Id = r.Id,
                FileName = r.FileName,
                UploadedAt = r.UploadedAt
            })
            .ToListAsync(cancellationToken);
    }
}
