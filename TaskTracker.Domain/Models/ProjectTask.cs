using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Domain.Models;

// Task status enumeration
public enum TaskStatus
{
    Todo = 0,
    InProgress = 1,
    Review = 2,
    Blocked = 3,
    Done = 4,
    Cancelled = 5
}

// Project task Domain model
public class ProjectTask
{
    public int Id { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public string Title { get; set; } = "";
    public string? Description { get; set; }

    public int ProjectId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Project Project { get; set; } = null!;

    public DateTime? Deadline { get; set; }
    public ICollection<Remark> Remarks { get; set; } = new List<Remark>();
    public int? AssignedUserId { get; set; }

    [ForeignKey(nameof(AssignedUserId))]
    public User? AssignedUser { get; set; }
    public List<Tag> Tags { get; set; } = new List<Tag>();
}