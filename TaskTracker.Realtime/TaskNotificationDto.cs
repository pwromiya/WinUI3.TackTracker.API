namespace TaskTracker.Realtime;

// Payload for task push-notifications (shared between hub and client)
public class TaskNotificationDto
{
    public int TaskId { get; set; }
    public string TaskTitle { get; set; } = "";
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = "";
    public string ActorLogin { get; set; } = "";  // Login of the user who triggered the event
    public bool IsAssignment { get; set; }        // true = newly assigned/reassigned, false = updated
}
