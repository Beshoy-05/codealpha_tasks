namespace JobBoard.Application.Features.Notifications;

public sealed class NotificationDto
{
    public int Id { get; set; }

    public string RecipientId { get; set; } = null!;

    public string? SenderId { get; set; }

    public string? SenderName { get; set; }

    public string Message { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
}
