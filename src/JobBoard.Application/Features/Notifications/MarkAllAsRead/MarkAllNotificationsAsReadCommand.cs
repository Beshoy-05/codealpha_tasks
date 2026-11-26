using JobBoard.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Notifications.MarkAllAsRead;

public sealed record MarkAllNotificationsAsReadCommand : IRequest;

public sealed class MarkAllNotificationsAsReadCommandHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<MarkAllNotificationsAsReadCommand>
{
    public async Task Handle(
        MarkAllNotificationsAsReadCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        await dbContext.Notifications
            .Where(n => n.RecipientId == userId && !n.IsRead)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(n => n.IsRead, true),
                cancellationToken);
    }
}
