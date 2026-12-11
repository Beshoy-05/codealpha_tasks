using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Notifications.GetMyNotifications;

public sealed class GetMyNotificationsQueryHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<GetMyNotificationsQuery, PaginatedList<NotificationDto>>
{
    public async Task<PaginatedList<NotificationDto>> Handle(
        GetMyNotificationsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var query = dbContext.Notifications
            .AsNoTracking()
            .Where(n => n.RecipientId == userId);

        if (request.UnreadOnly == true)
        {
            query = query.Where(n => !n.IsRead);
        }

        query = query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                RecipientId = n.RecipientId,
                SenderId = n.SenderId,
                SenderName = n.Sender != null ? n.Sender.FullName : null,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new PaginatedList<NotificationDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
