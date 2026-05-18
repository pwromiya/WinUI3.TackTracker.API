namespace TaskTracker.Application.Interfaces;

// Service for managing User-friendly notifications
public interface IMessageService
{
    Task<bool> ConfirmAsync(string message, string title);
    Task ShowErrorAsync(string message);
    Task ShowInformationAsync(string message);
    Task ShowWarningAsync(string message);
}
