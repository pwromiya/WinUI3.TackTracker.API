namespace TaskTracker.Realtime;

// Methods the server calls on connected clients
public interface ITaskNotificationClient
{
    Task TaskAssigned(TaskNotificationDto notification);
    Task TaskUpdated(TaskNotificationDto notification);
}
