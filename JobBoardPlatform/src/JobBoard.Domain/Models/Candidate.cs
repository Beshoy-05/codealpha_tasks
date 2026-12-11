namespace JobBoard.Models;

public class Candidate 
{

    public string UserId { get; set; } = null!;

    public string? Headline { get; set; }

    public string? Location { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public ICollection<Resume> Resumes { get; set; } = new List<Resume>();

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
