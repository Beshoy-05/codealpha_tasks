using EventRegistration.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace EventRegistration.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public const int FullNameMaxLength = 150;

    public string FullName { get; set; } = string.Empty;

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
