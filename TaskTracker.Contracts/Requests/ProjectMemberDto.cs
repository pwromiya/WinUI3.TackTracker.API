namespace TaskTracker.Contracts.Requests;

// Project member data transfer object
public class ProjectMemberDto
{
    public int UserId { get; set; }
    public string Login { get; set; } = "";
    public bool IsProcessAdmin { get; set; }
}
