using TaskTracker.Application.Interfaces;
using TaskTracker.Contracts.Requests;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Models;
using TaskTracker.Realtime;

namespace TaskTracker.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly IProjectRepository _projectRepository;
    private readonly ILoggerService _logger;
    private readonly INotificationDispatcher _notificationDispatcher;

    public TaskService(
        ITaskRepository repository,
        IProjectRepository projectRepository,
        ILoggerService logger,
        INotificationDispatcher notificationDispatcher)
    {
        _repository = repository;
        _projectRepository = projectRepository;
        _logger = logger;
        _notificationDispatcher = notificationDispatcher;
    }

    public async Task<ProjectTask> CreateTaskAsync(
        string title,
        string? description,
        int projectId,
        int status,
        DateTime? deadline,
        int? assignedUser,
        List<Tag> tags,
        int actingUserId,
        string actorLogin = "")
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new AppException("TaskNameEmpty");

        if (!await _projectRepository.IsUserProjectAdminAsync(projectId, actingUserId))
            throw new AppException("AccessDenied");

        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
            throw new AppException("ProjectNotFound");
        if (!Enum.IsDefined(typeof(TaskTracker.Domain.Models.TaskStatus), status))
            throw new AppException("InvalidTaskStatus");

        if (assignedUser.HasValue &&
            !await _projectRepository.IsValidAssigneeForProjectAsync(projectId, assignedUser.Value))
            throw new AppException("InvalidAssignee");

        var task = new ProjectTask
        {
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Status = (TaskTracker.Domain.Models.TaskStatus)status,
            ProjectId = projectId,
            CreatedAt = DateTime.Now,
            Deadline = deadline,
            AssignedUserId = assignedUser,
            Tags = tags
        };

        await _repository.AddAsync(task);
        await _repository.SaveChangesAsync();

        if (task.AssignedUserId is int assignee && assignee != actingUserId)
        {
            await _notificationDispatcher.NotifyTaskAssignedAsync(assignee, new TaskNotificationDto
            {
                TaskId = task.Id,
                TaskTitle = task.Title,
                ProjectId = task.ProjectId,
                ProjectName = project.Name,
                ActorLogin = actorLogin,
                IsAssignment = true
            });
        }

        _logger.LogInformation(
            "Adding new task with id: {taskId} for project with id: {taskProjectId} for user with id: {taskProjectUserId}",
            task.Id,
            task.ProjectId,
            project.UserId);

        return task;
    }

    public async Task<List<ProjectTask>> GetByProjectIdForUserAsync(
        int projectId,
        int userId,
        GetTasksRequest request)
    {
        if (!await _projectRepository.UserHasAccessToProjectAsync(projectId, userId))
            throw new AppException("AccessDenied");

        return await _repository.GetByProjectIdAsync(
            projectId,
            userId,
            request);
    }

    public async Task<ProjectTask?> GetByIdAsync(int taskId)
    {
        return await _repository.GetByIdAsync(taskId);
    }

    public async Task<TaskDto?> GetTaskDtoForUserAsync(int taskId, int userId)
    {
        if (!await _repository.CanUserAccessTaskAsync(taskId, userId))
            return null;

        var t = await _repository.GetByIdAsync(taskId);
        if (t == null)
            return null;

        return MapToDto(t);
    }

    public async Task UpdateTaskAsync(int taskId, TaskDto taskDto, int userId, string actorLogin = "")
    {
        var task = await _repository.GetByIdForUpdateAsync(taskId);
        if (task == null)
            throw new AppException("TaskNotFound");

        if (!await _projectRepository.IsUserProjectAdminAsync(task.ProjectId, userId))
            throw new AppException("AccessDenied");

        var oldAssigneeId = task.AssignedUserId;
        var oldStatus = task.Status;

        if (task.AssignedUserId != taskDto.AssignedUserId)
        {
            if (taskDto.AssignedUserId.HasValue &&
                !await _projectRepository.IsValidAssigneeForProjectAsync(task.ProjectId, taskDto.AssignedUserId.Value))
                throw new AppException("InvalidAssignee");

            task.AssignedUserId = taskDto.AssignedUserId;
        }

        if (string.IsNullOrWhiteSpace(taskDto.Title))
            throw new AppException("TaskNameEmpty");

        var newTitle = taskDto.Title.Trim();
        if (task.Title != newTitle)
        {
            _logger.LogInformation(
                "Task updated: Id={TaskId}, ProjectId={ProjectId}, UserId={UserId}, Title: '{Old}' -> '{New}'",
                task.Id, task.ProjectId, task.Project.UserId, task.Title, newTitle);
            task.Title = newTitle;
        }

        if (taskDto.Description != null)
        {
            var newDescription = string.IsNullOrWhiteSpace(taskDto.Description) ? null : taskDto.Description.Trim();
            if (task.Description != newDescription)
            {
                _logger.LogInformation(
                    "Task updated: Id={TaskId}, ProjectId={ProjectId}, UserId={UserId}, Description changed",
                    task.Id, task.ProjectId, task.Project.UserId);
                task.Description = newDescription;
            }
        }

        var newStatus = (TaskTracker.Domain.Models.TaskStatus)taskDto.Status;
        if (task.Status != newStatus)
        {
            _logger.LogInformation("Status: {Old} -> {New}", task.Status, newStatus);
            task.Status = newStatus;
        }

        if (task.Deadline != taskDto.Deadline)
            task.Deadline = taskDto.Deadline;

        task.Tags.Clear();
        foreach (var dto in taskDto.Tags ?? new List<TagDto>())
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                continue;

            task.Tags.Add(new Tag
            {
                Name = dto.Name.Trim(),
                ColorHex = string.IsNullOrWhiteSpace(dto.ColorHex) ? "#607D8B" : dto.ColorHex.Trim()
            });
        }

        await _repository.SaveChangesAsync();

        if (task.AssignedUserId is not int assignee || assignee == userId)
            return;

        var notification = new TaskNotificationDto
        {
            TaskId = task.Id,
            TaskTitle = task.Title,
            ProjectId = task.ProjectId,
            ProjectName = task.Project?.Name ?? "",
            ActorLogin = actorLogin
        };

        if (oldAssigneeId != task.AssignedUserId)
        {
            notification.IsAssignment = true;
            await _notificationDispatcher.NotifyTaskAssignedAsync(assignee, notification);
        }
        else if (oldStatus != task.Status)
        {
            await _notificationDispatcher.NotifyTaskUpdatedAsync(assignee, notification);
        }
    }

    public async Task DeleteTaskAsync(int taskId, int userId)
    {
        var task = await _repository.GetByIdAsync(taskId);
        if (task == null)
            throw new AppException("TaskNotFound");

        if (!await _projectRepository.IsUserProjectAdminAsync(task.ProjectId, userId))
            throw new AppException("AccessDenied");

        _repository.Remove(task);
        await _repository.SaveChangesAsync();
        _logger.LogInformation(
            "Deleting new task with id: {taskId} for project with id: {taskProjectId} by user with id: {taskProjectUserId}",
            task.Id,
            task.ProjectId,
            task.Project.UserId);
    }

    public Task<bool> CanUserModifyTaskAsync(int taskId, int userId) =>
        _repository.CanUserModifyTaskAsync(taskId, userId);

    private static TaskDto MapToDto(ProjectTask t) =>
        new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = (int)t.Status,
            CreatedAt = t.CreatedAt,
            Deadline = t.Deadline,
            AssignedUserId = t.AssignedUserId,
            AssignedUserName = t.AssignedUser != null ? t.AssignedUser.Login : "Not assigned",
            Remarks = t.Remarks.Select(r => new RemarkDto
            {
                Id = r.Id,
                Text = r.Text,
                CreatedAt = r.CreatedAt,
                UserId = r.UserId,
                UserLogin = r.User.Login
            }).ToList(),
            Tags = t.Tags.Select(tag => new TagDto
            {
                Id = tag.Id,
                Name = tag.Name,
                ColorHex = tag.ColorHex
            }).ToList()
        };
}
