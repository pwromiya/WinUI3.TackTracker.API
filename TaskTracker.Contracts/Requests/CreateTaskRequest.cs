namespace TaskTracker.Contracts.Requests;
public class CreateTaskRequest
{
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int ProjectId { get; set; }
    public int Status { get; set; } = 0;
    public DateTime? Deadline { get; set; }
    public int? AssignedUserId { get; set; }
    public List<TagDto> Tags { get; set; } = new List<TagDto>();
}
