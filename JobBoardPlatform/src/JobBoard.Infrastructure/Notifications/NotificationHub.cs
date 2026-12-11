using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace JobBoard.Infrastructure.Notifications;

[Authorize]
public sealed class NotificationHub : Hub;
