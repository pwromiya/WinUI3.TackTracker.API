using TaskTracker.Contracts.Requests;
using TaskTracker.Domain.Models;

namespace TaskTracker.Application.Interfaces;

// Interface for CRUD with Task
public interface ITaskService
{
    Task<ProjectTask> CreateTaskAsync(string title, string? description, int projectId, int status, DateTime? deadline, int? assignedUser, List<Tag> tags, int actingUserId, string actorLogin = "");
    Task<List<ProjectTask>> GetByProjectIdForUserAsync(
        int projectId,
        int userId,
        GetTasksRequest request);
    Task<ProjectTask?> GetByIdAsync(int taskId);
    Task<TaskDto?> GetTaskDtoForUserAsync(int taskId, int userId);
    Task UpdateTaskAsync(int taskId, TaskDto taskDto, int userId, string actorLogin = "");
    Task DeleteTaskAsync(int taskId, int userId);

    // Business logic: пользователь — локальный администратор процесса (владелец проекта).
    Task<bool> CanUserModifyTaskAsync(int taskId, int userId);
}