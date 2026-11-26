namespace JobBoard.Application.Common.Interfaces;

public interface INotificationService
{
    Task SendAsync(
        string recipientId,
        string? senderId,
        string message,
        CancellationToken cancellationToken = default);
}
