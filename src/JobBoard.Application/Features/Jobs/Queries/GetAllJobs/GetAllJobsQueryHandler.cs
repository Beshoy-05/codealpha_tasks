using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Common.Models;
using JobBoard.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Jobs.Queries.GetAllJobs;

public sealed class GetAllJobsQueryHandler(IJobBoardDbContext dbContext)
    : IRequestHandler<GetAllJobsQuery, PaginatedList<JobSummaryDto>>
{
    public async Task<PaginatedList<JobSummaryDto>> Handle(
        GetAllJobsQuery request,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Jobs.AsNoTracking().AsQueryable();

        var status = request.Status ?? JobStatus.Published;
        query = query.Where(j => j.Status == status);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(j =>
                j.Title.Contains(term) ||
                j.Description.Contains(term) ||
                j.Requirements.Contains(term) ||
                j.Location.Contains(term) ||
                j.Employer.CompanyName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(request.Location))
        {
            var location = request.Location.Trim();
            query = query.Where(j => j.Location.Contains(location));
        }

        if (request.EmploymentType.HasValue)
        {
            query = query.Where(j => j.EmploymentType == request.EmploymentType.Value);
        }

        if (request.ExperienceLevel.HasValue)
        {
            query = query.Where(j => j.ExperienceLevel == request.ExperienceLevel.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.EmployerId))
        {
            var employerId = request.EmployerId.Trim();
            query = query.Where(j => j.EmployerId == employerId);
        }

        query = (request.SortBy?.Trim().ToLowerInvariant(), request.SortDescending) switch
        {
            ("title", true) => query.OrderByDescending(j => j.Title).ThenByDescending(j => j.Id),
            ("title", false) => query.OrderBy(j => j.Title).ThenBy(j => j.Id),
            ("deadline", true) => query.OrderByDescending(j => j.Deadline).ThenByDescending(j => j.Id),
            ("deadline", false) => query.OrderBy(j => j.Deadline == null).ThenBy(j => j.Deadline).ThenBy(j => j.Id),
            (_, false) => query.OrderBy(j => j.CreatedAt).ThenBy(j => j.Id),
            _ => query.OrderByDescending(j => j.CreatedAt).ThenByDescending(j => j.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(j => new JobSummaryDto
            {
                Id = j.Id,
                EmployerId = j.EmployerId,
                CompanyName = j.Employer.CompanyName,
                Title = j.Title,
                Location = j.Location,
                EmploymentType = j.EmploymentType,
                ExperienceLevel = j.ExperienceLevel,
                Status = j.Status,
                CreatedAt = j.CreatedAt,
                Deadline = j.Deadline
            })
            .ToListAsync(cancellationToken);

        return new PaginatedList<JobSummaryDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
