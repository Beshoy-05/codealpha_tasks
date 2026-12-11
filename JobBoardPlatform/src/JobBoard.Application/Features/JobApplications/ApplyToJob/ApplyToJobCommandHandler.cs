using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using JobBoard.Enums;
using JobBoard.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.JobApplications.ApplyToJob;

public sealed class ApplyToJobCommandHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser,
    INotificationService notificationService)
    : IRequestHandler<ApplyToJobCommand, JobApplicationDto>
{
    public async Task<JobApplicationDto> Handle(
        ApplyToJobCommand request,
        CancellationToken cancellationToken)
    {
        var candidateId = currentUser.UserId;

        var candidateName = await dbContext.Candidates
            .AsNoTracking()
            .Where(c => c.UserId == candidateId)
            .Select(c => c.User.FullName)
            .FirstOrDefaultAsync(cancellationToken);

        if (candidateName is null)
        {
            throw new NotFoundException($"Candidate profile for user '{candidateId}' was not found.");
        }

        var job = await dbContext.Jobs
            .AsNoTracking()
            .Where(j => j.Id == request.JobId)
            .Select(j => new { j.Title, j.EmployerId, j.Status, j.Deadline })
            .FirstOrDefaultAsync(cancellationToken);

        if (job is null)
        {
            throw new JobNotFoundException(request.JobId);
        }

        if (job.Status != JobStatus.Published)
        {
            throw new InvalidOperationException("You can only apply to published jobs.");
        }

        if (job.Deadline.HasValue && job.Deadline.Value < DateTime.UtcNow)
        {
            throw new InvalidOperationException("The application deadline for this job has passed.");
        }

        var alreadyApplied = await dbContext.JobApplications
            .AnyAsync(
                a => a.CandidateId == candidateId && a.JobId == request.JobId,
                cancellationToken);

        if (alreadyApplied)
        {
            throw new InvalidOperationException("You have already applied to this job.");
        }

        if (request.ResumeId.HasValue)
        {
            var resumeOwnedByCandidate = await dbContext.Resumes
                .AnyAsync(
                    r => r.Id == request.ResumeId.Value && r.CandidateId == candidateId,
                    cancellationToken);

            if (!resumeOwnedByCandidate)
            {
                throw new NotFoundException(
                    $"Resume with ID '{request.ResumeId.Value}' was not found for this candidate.");
            }
        }

        var jobApplication = new JobApplication
        {
            CandidateId = candidateId,
            JobId = request.JobId,
            ResumeId = request.ResumeId,
            CoverLetter = request.CoverLetter
        };

        dbContext.JobApplications.Add(jobApplication);
        await dbContext.SaveChangesAsync(cancellationToken);

        await notificationService.SendAsync(
            recipientId: job.EmployerId,
            senderId: candidateId,
            message: $"New application received from {candidateName} for '{job.Title}'.",
            cancellationToken);

        return new JobApplicationDto
        {
            Id = jobApplication.Id,
            CandidateId = jobApplication.CandidateId,
            JobId = jobApplication.JobId,
            ResumeId = jobApplication.ResumeId,
            CoverLetter = jobApplication.CoverLetter,
            Status = jobApplication.Status,
            AppliedAt = jobApplication.AppliedAt
        };
    }
}
