using JobBoard.Enums;

namespace JobBoard.Application.Features.JobApplications.GetMyApplications;

public sealed class MyJobApplicationDto
{
    public int ApplicationId { get; set; }

    public int JobId { get; set; }

    public string JobTitle { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public string JobLocation { get; set; } = null!;

    public int? ResumeId { get; set; }

    public string? ResumeFileName { get; set; }

    public ApplicationStatus Status { get; set; }

    public DateTime AppliedAt { get; set; }
}
