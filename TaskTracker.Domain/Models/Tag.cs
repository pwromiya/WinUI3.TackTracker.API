namespace TaskTracker.Domain.Models;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ColorHex { get; set; } = "#FFFFFF";
    public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}