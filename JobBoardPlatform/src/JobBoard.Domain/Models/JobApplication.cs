
using JobBoard.Domain.Common;
using JobBoard.Enums;

namespace JobBoard.Models;

public class JobApplication:BaseEntity
{
    
    public string CandidateId { get; set; } = null!;

    public int JobId { get; set; }

    public int? ResumeId { get; set; }

    public string? CoverLetter { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public Candidate Candidate { get; set; } = null!;

    public Job Job { get; set; } = null!;

    public Resume? Resume { get; set; }
}
