using Microsoft.AspNetCore.SignalR;
using TaskTracker.Application.Interfaces;
using TaskTracker.Realtime;

namespace TaskTracker.Infrastructure.Services;

public sealed class SignalRNotificationDispatcher : INotificationDispatcher
{
    private readonly IHubContext<TaskHub, ITaskNotificationClient> _hubContext;

    public SignalRNotificationDispatcher(IHubContext<TaskHub, ITaskNotificationClient> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyTaskAssignedAsync(int userId, TaskNotificationDto notification) =>
        _hubContext.Clients.Group($"user_{userId}").TaskAssigned(notification);

    public Task NotifyTaskUpdatedAsync(int userId, TaskNotificationDto notification) =>
        _hubContext.Clients.Group($"user_{userId}").TaskUpdated(notification);
}
