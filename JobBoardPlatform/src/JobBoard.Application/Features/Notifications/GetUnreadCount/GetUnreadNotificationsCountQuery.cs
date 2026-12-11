using JobBoard.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Notifications.GetUnreadCount;

public sealed record GetUnreadNotificationsCountQuery : IRequest<int>;

public sealed class GetUnreadNotificationsCountQueryHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<GetUnreadNotificationsCountQuery, int>
{
    public async Task<int> Handle(
        GetUnreadNotificationsCountQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        return await dbContext.Notifications
            .AsNoTracking()
            .CountAsync(n => n.RecipientId == userId && !n.IsRead, cancellationToken);
    }
}
