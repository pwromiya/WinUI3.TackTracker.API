using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces;
using TaskTracker.Contracts.Requests;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Models;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories;

// Repository for database Task access (CRUD with db)
public class EfTaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public EfTaskRepository(AppDbContext context)
    {
        _context = context;
    }

    // Write
    public async Task AddAsync(ProjectTask task)
    {
        try
        {
            await _context.ProjectTasks.AddAsync(task);
        }
        catch (Exception ex)
        {
            throw new AppException("DbAddFailed", ex);
        }
    }

    // Read
    public async Task<List<ProjectTask>> GetByProjectIdAsync(
        int projectId,
        int userId,
        GetTasksRequest request)
    {
        try
        {
            var query = _context.ProjectTasks
                .AsNoTracking()
                .Include(t => t.Tags)
                .Include(t => t.Remarks)
                    .ThenInclude(r => r.User)
                .Include(t => t.AssignedUser)
                .Where(t => t.ProjectId == projectId)
                .AsSplitQuery();


            // Вывод пойдет в окно Output (Отладка) в Visual Studio
            System.Diagnostics.Debug.WriteLine($"OnlyMyTasks: {request.OnlyMyTasks}");
            System.Diagnostics.Debug.WriteLine($"SortBy: {request.SortBy}");

            if (request.Tags != null)
            {
                foreach (var tag in request.Tags)
                    System.Diagnostics.Debug.WriteLine($"Tag: {tag}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Tags = null");
            }


            // only user tasks
            if (request.OnlyMyTasks)
            {
                query = query.Where(t => t.AssignedUserId == userId);
            }

            // tag filter
            if (request.Tags != null && request.Tags.Any())
            {
                query = query.Where(t =>
                    request.Tags.All(reqTag =>
                        t.Tags.Any(tag => tag.Name == reqTag)));
            }

            // sorting
            query = request.SortBy switch
            {
                "deadline" => request.Descending
                    ? query.OrderByDescending(t => t.Deadline)
                    : query.OrderBy(t => t.Deadline),

                "created" => request.Descending
                    ? query.OrderByDescending(t => t.CreatedAt)
                    : query.OrderBy(t => t.CreatedAt),

                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            return await query.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<ProjectTask?> GetByIdAsync(int taskId)
    {
        try
        {
            return await _context.ProjectTasks
                .AsNoTracking()
                .Include(t => t.Project)
                .Include(t => t.Tags)
                .Include(t => t.AssignedUser)
                .Include(t => t.Remarks)
                    .ThenInclude(r => r.User)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Id == taskId);
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<ProjectTask?> GetByIdForUpdateAsync(int taskId)
    {
        try
        {
            return await _context.ProjectTasks
                .Include(t => t.Project)
                .Include(t => t.Tags)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Id == taskId);
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    // Update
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

    // Delete
    public void Remove(ProjectTask task)
    {
        try
        {
            _context.ProjectTasks.Remove(task);
        }
        catch (Exception ex)
        {
            throw new AppException("DbDeleteFailed", ex);
        }
    }

    // Business: владелец проекта (локальный админ процесса).
    public async Task<bool> CanUserModifyTaskAsync(int taskId, int userId)
    {
        try
        {
            return await _context.ProjectTasks
                .AnyAsync(t => t.Id == taskId && t.Project.UserId == userId);
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<bool> CanUserAccessTaskAsync(int taskId, int userId)
    {
        try
        {
            return await _context.ProjectTasks
                .AnyAsync(t => t.Id == taskId &&
                    (t.Project.UserId == userId ||
                     _context.ProjectMembers.Any(m => m.ProjectId == t.ProjectId && m.UserId == userId)));
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }
}