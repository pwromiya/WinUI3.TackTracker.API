using Microsoft.AspNetCore.SignalR.Client;

namespace TaskTracker.Realtime;

// SignalR implementation of INotificationService; holds a single long-lived hub connection
public sealed class SignalRNotificationService : INotificationService, IAsyncDisposable
{
    private readonly string _hubUrl;
    private HubConnection? _connection;

    public event Action<TaskNotificationDto>? NotificationReceived;

    public SignalRNotificationService(string hubUrl)
    {
        _hubUrl = hubUrl;
    }

    // Connect
    public async Task ConnectAsync(string jwtToken, int userId)
    {
        // Reconnecting (e.g. account switch) — clean up the previous connection first
        if (_connection is not null)
            await DisconnectAsync();

        _connection = new HubConnectionBuilder()
            .WithUrl(_hubUrl, options =>
            {
                // SignalR sends the token as a query-string for WebSocket upgrades
                options.AccessTokenProvider = () => Task.FromResult<string?>(jwtToken);
            })
            .WithAutomaticReconnect()
            .Build();

        // Subscribe to server-side hub methods by name
        _connection.On<TaskNotificationDto>(nameof(ITaskNotificationClient.TaskAssigned),
            notification => NotificationReceived?.Invoke(notification));

        _connection.On<TaskNotificationDto>(nameof(ITaskNotificationClient.TaskUpdated),
            notification => NotificationReceived?.Invoke(notification));

        await _connection.StartAsync();

        // Ask the server to add this connection to the personal user group
        await _connection.InvokeAsync("JoinUserGroup");
    }

    // Disconnect
    public async Task DisconnectAsync()
    {
        if (_connection is null) return;

        await _connection.StopAsync();
        await _connection.DisposeAsync();
        _connection = null;
    }

    public async ValueTask DisposeAsync() => await DisconnectAsync();
}
