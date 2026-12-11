
using JobBoard.Domain.Common;
using JobBoard.Enums;

namespace JobBoard.Models;

public class Job : BaseEntity
{
    public string EmployerId { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Requirements { get; set; } = null!;

    public string Location { get; set; } = null!;

    public EmploymentType EmploymentType { get; set; }

    public ExperienceLevel ExperienceLevel { get; set; }

    public JobStatus Status { get; set; } = JobStatus.Published;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? Deadline { get; set; }

    public Employer Employer { get; set; } = null!;

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
