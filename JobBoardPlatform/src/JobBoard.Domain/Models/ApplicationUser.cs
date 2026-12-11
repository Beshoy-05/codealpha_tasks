
using Microsoft.AspNetCore.Identity;

namespace JobBoard.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = null!;

    public Employer? Employer { get; set; }

    public Candidate? Candidate { get; set; }
}
