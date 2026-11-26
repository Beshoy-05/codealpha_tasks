using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Jobs.Queries.GetJobs;

public sealed class GetJobQueryHandler(IJobBoardDbContext dbContext) : IRequestHandler<GetJobQuery, JobDto>
{
    public async Task<JobDto> Handle(GetJobQuery request, CancellationToken cancellationToken)
    {
        var job = await dbContext.Jobs
            .AsNoTracking()
            .Where(j => j.Id == request.JobId)
            .Select(j => new JobDto
            {
                Id = j.Id,
                EmployerId = j.EmployerId,
                Title = j.Title,
                Description = j.Description,
                Requirements = j.Requirements,
                Location = j.Location,
                EmploymentType = j.EmploymentType,
                ExperienceLevel = j.ExperienceLevel,
                Status = j.Status,
                CreatedAt = j.CreatedAt,
                Deadline = j.Deadline
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (job is null)
        {
            throw new JobNotFoundException(request.JobId);
        }

        return job;
    }
}
