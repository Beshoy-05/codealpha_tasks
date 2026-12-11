
namespace JobBoard.Models;

public class Employer
{

    public string UserId { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public string? Description { get; set; }

    public string? Website { get; set; }

    public string? Location { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}
