using JobBoard.Enums;

namespace JobBoard.Application.Features.JobApplications.ApplyToJob;

public sealed class JobApplicationDto
{
    public int Id { get; set; }

    public string CandidateId { get; set; } = null!;

    public int JobId { get; set; }

    public int? ResumeId { get; set; }

    public string? CoverLetter { get; set; }

    public ApplicationStatus Status { get; set; }

    public DateTime AppliedAt { get; set; }
}
