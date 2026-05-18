using TaskTracker.Domain.Models;

namespace TaskTracker.Application.Interfaces;

public interface IRemarkRepository
{
    Task<Remark?> GetByIdAsync(int id);
    Task<List<Remark>> GetByTaskIdAsync(int taskId);
    Task AddAsync(Remark remark);
    void Remove(Remark remark);
    Task SaveChangesAsync();
}