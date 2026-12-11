using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using JobBoard.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Resumes.DownloadResume;

public sealed class DownloadResumeQueryHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser,
    IFileStorageService fileStorageService)
    : IRequestHandler<DownloadResumeQuery, DownloadedResumeResult>
{
    public async Task<DownloadedResumeResult> Handle(
        DownloadResumeQuery request,
        CancellationToken cancellationToken)
    {
        var requesterId = currentUser.UserId;

        var resume = await dbContext.Resumes
            .AsNoTracking()
            .Where(r => r.Id == request.ResumeId)
            .Select(r => new { r.Id, r.CandidateId, r.FileName, r.FileUrl })
            .FirstOrDefaultAsync(cancellationToken);

        if (resume is null)
        {
            throw new NotFoundException($"Resume with ID '{request.ResumeId}' was not found.");
        }

        var isOwner = resume.CandidateId == requesterId;

        var isAuthorizedEmployer = currentUser.IsInRole(Roles.Employer) && await dbContext.JobApplications
            .AsNoTracking()
            .AnyAsync(
                a => a.ResumeId == resume.Id && a.Job.EmployerId == requesterId,
                cancellationToken);

        if (!isOwner && !isAuthorizedEmployer)
        {
            throw new ForbiddenAccessException("You are not authorized to download this resume.");
        }

        var (content, contentType) = await fileStorageService.OpenReadAsync(resume.FileUrl, cancellationToken);
        return new DownloadedResumeResult(content, contentType, resume.FileName);
    }
}
