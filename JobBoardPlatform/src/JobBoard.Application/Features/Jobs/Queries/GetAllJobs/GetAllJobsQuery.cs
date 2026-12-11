using JobBoard.Application.Common.Models;
using JobBoard.Enums;
using MediatR;

namespace JobBoard.Application.Features.Jobs.Queries.GetAllJobs;

public sealed record GetAllJobsQuery : IRequest<PaginatedList<JobSummaryDto>>
{
    public string? SearchTerm { get; init; }

    public string? Location { get; init; }

    public EmploymentType? EmploymentType { get; init; }

    public ExperienceLevel? ExperienceLevel { get; init; }

    public JobStatus? Status { get; init; }

    public string? EmployerId { get; init; }

    public string? SortBy { get; init; }

    public bool SortDescending { get; init; } = true;

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}
