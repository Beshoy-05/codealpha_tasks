using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Features.Notifications;
using JobBoard.Domain.Models;
using JobBoard.Infrastructure.Persistence;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JobBoard.Infrastructure.Notifications;

public sealed class SignalRNotificationService(
    JobBoardDbContext dbContext,
    IHubContext<NotificationHub> hubContext,
    ILogger<SignalRNotificationService> logger) : INotificationService
{
    public const string HubRoute = "/hubs/notifications";
    public const string ClientMethod = "ReceiveNotification";

    public async Task SendAsync(
        string recipientId,
        string? senderId,
        string message,
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            RecipientId = recipientId,
            SenderId = senderId,
            Message = message,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Notifications.Add(notification);
        await dbContext.SaveChangesAsync(cancellationToken);

        string? senderName = null;
        if (!string.IsNullOrWhiteSpace(senderId))
        {
            senderName = await dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == senderId)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var dto = new NotificationDto
        {
            Id = notification.Id,
            RecipientId = notification.RecipientId,
            SenderId = notification.SenderId,
            SenderName = senderName,
            Message = notification.Message,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };

        try
        {
            await hubContext.Clients
                .User(recipientId)
                .SendAsync(ClientMethod, dto, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(
                ex,
                "Notification {NotificationId} was saved to DB, but real-time SignalR push to user {RecipientId} failed.",
                notification.Id,
                recipientId);
        }
    }
}
