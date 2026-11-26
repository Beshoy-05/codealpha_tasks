using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using JobBoard.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Jobs.Command.CreateJob;

public sealed class CreateJobCommandHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<CreateJobCommand, int>
{
    public async Task<int> Handle(CreateJobCommand request, CancellationToken cancellationToken)
    {
        var employerId = currentUser.UserId;

        var employerExists = await dbContext.Employers
            .AnyAsync(e => e.UserId == employerId, cancellationToken);

        if (!employerExists)
        {
            throw new NotFoundException($"Employer profile for user '{employerId}' was not found.");
        }

        var job = new Job
        {
            Title = request.Title,
            Description = request.Description,
            Requirements = request.Requirements,
            Location = request.Location,
            EmploymentType = request.EmploymentType,
            ExperienceLevel = request.Level,
            Deadline = request.Deadline,
            EmployerId = employerId
        };

        dbContext.Jobs.Add(job);
        await dbContext.SaveChangesAsync(cancellationToken);

        return job.Id;
    }
}
