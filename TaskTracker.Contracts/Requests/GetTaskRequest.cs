namespace TaskTracker.Contracts.Requests;

public class GetTasksRequest
{
    public List<string>? Tags { get; set; }

    public bool OnlyMyTasks { get; set; }

    public string? SortBy { get; set; }

    public bool Descending { get; set; }
}