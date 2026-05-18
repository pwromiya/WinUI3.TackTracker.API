using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Models;

namespace TaskTracker.Application.Services;

public class RemarkService : IRemarkService
{
    private readonly IRemarkRepository _remarkRepository;
    private readonly ITaskRepository _taskRepository;

    public RemarkService(IRemarkRepository remarkRepository, ITaskRepository taskRepository)
    {
        _remarkRepository = remarkRepository;
        _taskRepository = taskRepository;
    }

    public async Task<Remark> AddRemarkAsync(int taskId, string text, int userId)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new AppException("RemarkTextEmpty");

        if (!await _taskRepository.CanUserAccessTaskAsync(taskId, userId))
            throw new AppException("AccessDenied");

        var remark = new Remark
        {
            ProjectTaskId = taskId,
            UserId = userId,
            Text = text.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _remarkRepository.AddAsync(remark);
        await _remarkRepository.SaveChangesAsync();

        return await _remarkRepository.GetByIdAsync(remark.Id);
    }

    public async Task<List<Remark>> GetByTaskIdAsync(int taskId, int userId)
    {
        if (!await _taskRepository.CanUserAccessTaskAsync(taskId, userId))
            throw new AppException("AccessDenied");

        return await _remarkRepository.GetByTaskIdAsync(taskId);
    }

    public async Task DeleteRemarkAsync(int remarkId, int userId)
    {
        var remark = await _remarkRepository.GetByIdAsync(remarkId);

        if (remark == null)
            throw new AppException("RemarkNotFound");

        bool isAuthor = remark.UserId == userId;
        bool isProcessAdmin = await _taskRepository.CanUserModifyTaskAsync(remark.ProjectTaskId, userId);

        if (!isAuthor && !isProcessAdmin)
            throw new AppException("AccessDenied");

        _remarkRepository.Remove(remark);
        await _remarkRepository.SaveChangesAsync();
    }
}
