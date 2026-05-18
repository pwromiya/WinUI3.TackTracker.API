namespace TaskTracker.Contracts.Requests;

public class CreateRemarkRequest
{
    public string Text { get; set; } = string.Empty;
    public int TaskId { get; set; }
}