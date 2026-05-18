using TaskTracker.Domain.Models;

namespace TaskTracker.Application.Interfaces;

public interface IRemarkService
{
    Task<Remark> AddRemarkAsync(int taskId, string text, int userId);
    Task<List<Remark>> GetByTaskIdAsync(int taskId, int userId);
    Task DeleteRemarkAsync(int remarkId, int userId);
}