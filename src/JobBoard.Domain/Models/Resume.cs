
using JobBoard.Domain.Common;

namespace JobBoard.Models;

public class Resume : BaseEntity
{
  

    public string CandidateId { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public Candidate Candidate { get; set; } = null!;

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
