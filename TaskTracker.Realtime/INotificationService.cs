namespace TaskTracker.Realtime;

// Client-side notification service; registered as Singleton in DI
public interface INotificationService
{
    // Fired on a SignalR thread — marshal to the UI thread before touching UI elements
    event Action<TaskNotificationDto> NotificationReceived;

    // Opens a hub connection authenticated with the current user's JWT token
    Task ConnectAsync(string jwtToken, int userId);

    // Closes the connection (call on logout)
    Task DisconnectAsync();
}
