using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Models;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories;

public class EfRemarkRepository : IRemarkRepository
{
    private readonly AppDbContext _context;

    public EfRemarkRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Remark?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Remarks
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.ProjectTask)
                    .ThenInclude(t => t.Project)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<List<Remark>> GetByTaskIdAsync(int taskId)
    {
        try
        {
            return await _context.Remarks
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.ProjectTask)
                    .ThenInclude(t => t.Project)
                .Where(r => r.ProjectTaskId == taskId)
                .OrderBy(r => r.CreatedAt)
                .AsSplitQuery()
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task AddAsync(Remark remark)
    {
        try
        {
            await _context.Remarks.AddAsync(remark);
        }
        catch (Exception ex)
        {
            throw new AppException("DbAddFailed", ex);
        }
    }

    public void Remove(Remark remark)
    {
        try
        {
            _context.Remarks.Remove(remark);
        }
        catch (Exception ex)
        {
            throw new AppException("DbDeleteFailed", ex);
        }
    }

    public async Task SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new AppException("DbSaveFailed", ex);
        }
    }
}