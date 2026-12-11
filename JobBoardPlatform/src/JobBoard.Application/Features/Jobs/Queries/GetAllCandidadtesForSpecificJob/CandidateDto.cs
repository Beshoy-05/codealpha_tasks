using JobBoard.Enums;

namespace JobBoard.Application.Features.Jobs.Queries.GetAllCandidadtesForSpecificJob;

public class CandidateDto
{
    public int ApplicationId { get; set; }

    public string UserId { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Headline { get; set; }

    public string? Location { get; set; }

    public int? ResumeId { get; set; }

    public string? CoverLetter { get; set; }

    public ApplicationStatus Status { get; set; }

    public DateTime AppliedAt { get; set; }
}
