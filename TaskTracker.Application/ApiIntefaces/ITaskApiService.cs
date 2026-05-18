using TaskTracker.Contracts.Requests;

namespace TaskTracker.Application.ApiInterfaces;

/// <summary>
/// A service providing task-related API operations.
/// </summary>
public interface ITaskApiService
{
    Task CreateTaskAsync(CreateTaskRequest request);

    Task UpdateTaskAsync(int taskId, TaskDto dto);

    Task DeleteTaskAsync(int id);

    Task<List<TaskDto>> GetByProjectIdAsync(
        int projectId,
        GetTasksRequest request);
}
