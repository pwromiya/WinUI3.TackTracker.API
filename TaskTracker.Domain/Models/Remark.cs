using TaskTracker.Domain.Models;

public class Remark
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int ProjectTaskId { get; set; }
    public ProjectTask ProjectTask { get; set; } = null!;
}