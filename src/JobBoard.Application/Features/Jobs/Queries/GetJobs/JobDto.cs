using JobBoard.Enums;

namespace JobBoard.Application.Features.Jobs.Queries.GetJobs;

public class JobDto
{
    public int Id { get; set; }

    public string EmployerId { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Requirements { get; set; } = null!;

    public string Location { get; set; } = null!;

    public EmploymentType EmploymentType { get; set; }

    public ExperienceLevel ExperienceLevel { get; set; }

    public JobStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? Deadline { get; set; }
}
