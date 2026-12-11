using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Resumes.DeleteResume;

public sealed class DeleteResumeCommandHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser,
    IFileStorageService fileStorageService)
    : IRequestHandler<DeleteResumeCommand>
{
    public async Task Handle(DeleteResumeCommand request, CancellationToken cancellationToken)
    {
        var candidateId = currentUser.UserId;

        var resume = await dbContext.Resumes
            .FirstOrDefaultAsync(
                r => r.Id == request.ResumeId && r.CandidateId == candidateId,
                cancellationToken);

        if (resume is null)
        {
            throw new NotFoundException($"Resume with ID '{request.ResumeId}' was not found.");
        }

        var storedPath = resume.FileUrl;

        dbContext.Resumes.Remove(resume);
        await dbContext.SaveChangesAsync(cancellationToken);

        await fileStorageService.DeleteAsync(storedPath, cancellationToken);
    }
}
