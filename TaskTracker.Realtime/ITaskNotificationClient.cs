namespace TaskTracker.Realtime;

// Methods the server calls on connected clients (strongly-typed hub contract)
public interface ITaskNotificationClient
{
    Task TaskAssigned(TaskNotificationDto notification);  // Task assigned or reassigned to the user
    Task TaskUpdated(TaskNotificationDto notification);   // Task the user is assigned to was modified
}
