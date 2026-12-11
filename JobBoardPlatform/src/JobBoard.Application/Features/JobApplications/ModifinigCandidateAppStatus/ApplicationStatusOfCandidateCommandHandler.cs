using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.JobApplications.ModifinigCandidateAppStatus;

public sealed class ApplicationStatusOfCandidateCommandHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser,
    INotificationService notificationService)
    : IRequestHandler<ApplicationStatusOfCandidateCommand>
{
    public async Task Handle(
        ApplicationStatusOfCandidateCommand request,
        CancellationToken cancellationToken)
    {
        var result = await dbContext.JobApplications
            .Where(a => a.Id == request.ApplicationId)
            .Select(a => new
            {
                Application = a,
                a.Job.EmployerId,
                JobTitle = a.Job.Title,
                CompanyName = a.Job.Employer.CompanyName
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (result is null)
        {
            throw new NotFoundException($"Job application with ID '{request.ApplicationId}' was not found.");
        }

        if (result.EmployerId != currentUser.UserId)
        {
            throw new ForbiddenAccessException("You are not authorized to update this job application.");
        }

        var statusChanged = result.Application.Status != request.Status;
        result.Application.Status = request.Status;
        await dbContext.SaveChangesAsync(cancellationToken);

        if (statusChanged)
        {
            await notificationService.SendAsync(
                recipientId: result.Application.CandidateId,
                senderId: currentUser.UserId,
                message: $"Your application for '{result.JobTitle}' at {result.CompanyName} has been updated to '{request.Status}'.",
                cancellationToken);
        }
    }
}
