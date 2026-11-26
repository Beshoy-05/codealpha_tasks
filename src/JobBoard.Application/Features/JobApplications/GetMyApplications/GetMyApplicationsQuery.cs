using JobBoard.Application.Common.Models;
using JobBoard.Enums;
using MediatR;

namespace JobBoard.Application.Features.JobApplications.GetMyApplications;

public sealed record GetMyApplicationsQuery : IRequest<PaginatedList<MyJobApplicationDto>>
{
    public ApplicationStatus? Status { get; init; }

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}
