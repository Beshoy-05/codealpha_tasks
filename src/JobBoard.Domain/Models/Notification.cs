using JobBoard.Domain.Common;
using JobBoard.Models;

namespace JobBoard.Domain.Models;

public class Notification : BaseEntity
{
    public string RecipientId { get; set; } = default!;

    public string? SenderId { get; set; }

    public string Message { get; set; } = default!;

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser Recipient { get; set; } = null!;

    public ApplicationUser? Sender { get; set; }
}
