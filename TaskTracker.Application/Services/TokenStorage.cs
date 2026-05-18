namespace TaskTracker.Application.Services;

/// <summary>
/// Storage for JWT authentication token and minimal user info for the UI.
/// </summary>
public class TokenStorage
{
    public string? Token { get; set; }

    public string? CurrentLogin { get; set; }

    public int? CurrentUserId { get; set; }

    public void Clear()
    {
        Token = null;
        CurrentLogin = null;
        CurrentUserId = null;
    }
}
