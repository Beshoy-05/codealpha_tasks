using JobBoard.Application.Common.Models;
using MediatR;

namespace JobBoard.Application.Features.Notifications.GetMyNotifications;

public sealed record GetMyNotificationsQuery : IRequest<PaginatedList<NotificationDto>>
{
    public bool? UnreadOnly { get; init; }

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}
