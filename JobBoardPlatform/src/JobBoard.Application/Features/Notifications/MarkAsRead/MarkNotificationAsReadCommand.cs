using FluentValidation;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Notifications.MarkAsRead;

public sealed record MarkNotificationAsReadCommand(int NotificationId) : IRequest;

public sealed class MarkNotificationAsReadCommandValidator : AbstractValidator<MarkNotificationAsReadCommand>
{
    public MarkNotificationAsReadCommandValidator()
    {
        RuleFor(x => x.NotificationId)
            .GreaterThan(0)
            .WithMessage("NotificationId must be greater than 0.");
    }
}

public sealed class MarkNotificationAsReadCommandHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser)
    : IRequestHandler<MarkNotificationAsReadCommand>
{
    public async Task Handle(
        MarkNotificationAsReadCommand request,
        CancellationToken cancellationToken)
    {
        var notification = await dbContext.Notifications
            .FirstOrDefaultAsync(n => n.Id == request.NotificationId, cancellationToken);

        if (notification is null)
        {
            throw new NotFoundException($"Notification with ID '{request.NotificationId}' was not found.");
        }

        if (notification.RecipientId != currentUser.UserId)
        {
            throw new ForbiddenAccessException("You are not authorized to modify this notification.");
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
