using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.JobApplications.GetMyApplications;

public sealed class GetMyApplicationsQueryHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<GetMyApplicationsQuery, PaginatedList<MyJobApplicationDto>>
{
    public async Task<PaginatedList<MyJobApplicationDto>> Handle(
        GetMyApplicationsQuery request,
        CancellationToken cancellationToken)
    {
        var candidateId = currentUser.UserId;

        var query = dbContext.JobApplications
            .AsNoTracking()
            .Where(a => a.CandidateId == candidateId);

        if (request.Status.HasValue)
        {
            query = query.Where(a => a.Status == request.Status.Value);
        }

        query = query
            .OrderByDescending(a => a.AppliedAt)
            .ThenByDescending(a => a.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new MyJobApplicationDto
            {
                ApplicationId = a.Id,
                JobId = a.JobId,
                JobTitle = a.Job.Title,
                CompanyName = a.Job.Employer.CompanyName,
                JobLocation = a.Job.Location,
                ResumeId = a.ResumeId,
                ResumeFileName = a.Resume != null ? a.Resume.FileName : null,
                Status = a.Status,
                AppliedAt = a.AppliedAt
            })
            .ToListAsync(cancellationToken);

        return new PaginatedList<MyJobApplicationDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
