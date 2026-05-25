using TaskTracker.Realtime;

namespace TaskTracker.Application.Interfaces;

public interface INotificationDispatcher
{
    Task NotifyTaskAssignedAsync(int userId, TaskNotificationDto notification);
    Task NotifyTaskUpdatedAsync(int userId, TaskNotificationDto notification);
}