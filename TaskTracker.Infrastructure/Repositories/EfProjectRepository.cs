using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces;
using TaskTracker.Contracts.Requests;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Models;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories;

// Repository for database Project access (CRUD with db)
public class EfProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;
    public EfProjectRepository(AppDbContext context)
    {
        _context = context;

    }

    // Write
    public async Task AddAsync(Project project)
    {
        try
        {
            await _context.Projects.AddAsync(project);
        }
        catch (Exception ex)
        {
            throw new AppException("DbAddFailed", ex);
        }
    }

    // Read
    public async Task<Project?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Projects
                .AsNoTracking()
                .Include(p => p.Tasks)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<List<Project>> GetUserProjectsAsync(int userId)
    {
        try
        {
            return await _context.Projects
                .AsNoTracking()
                .Where(p =>
                    p.UserId == userId ||
                    _context.ProjectMembers.Any(m => m.ProjectId == p.Id && m.UserId == userId))
                .Include(p => p.Tasks)
                .AsSplitQuery()
                .ToListAsync();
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
    public void Remove(Project project)
    {
        try
        {
            _context.Projects.Remove(project);
        }
        catch (Exception ex)
        {
            throw new AppException("DbDeleteFailed", ex);
        }
    }

    public async Task<bool> ExistsAsync(string name, int userId)
    {
        return await _context.Projects.AnyAsync(p => p.Name == name && p.UserId == userId);
    }

    public async Task<bool> UserHasAccessToProjectAsync(int projectId, int userId)
    {
        try
        {
            return await _context.Projects.AnyAsync(p =>
                p.Id == projectId &&
                (p.UserId == userId ||
                 _context.ProjectMembers.Any(m => m.ProjectId == p.Id && m.UserId == userId)));
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<bool> IsUserProjectAdminAsync(int projectId, int userId)
    {
        try
        {
            return await _context.Projects.AnyAsync(p => p.Id == projectId && p.UserId == userId);
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<bool> IsValidAssigneeForProjectAsync(int projectId, int assigneeUserId)
    {
        try
        {
            return await _context.Projects.AnyAsync(p =>
                p.Id == projectId &&
                (p.UserId == assigneeUserId ||
                 _context.ProjectMembers.Any(m => m.ProjectId == p.Id && m.UserId == assigneeUserId)));
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<List<ProjectMemberDto>> GetMembersForProjectAsync(int projectId)
    {
        try
        {
            return await _context.ProjectMembers
                .AsNoTracking()
                .Include(m => m.User)
                .AsSplitQuery()
                .Where(m => m.ProjectId == projectId)
                .Select(m => new ProjectMemberDto
                {
                    UserId = m.UserId,
                    Login = m.User.Login
                })
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task<ProjectMember?> FindMemberAsync(int projectId, int userId)
    {
        try
        {
            return await _context.ProjectMembers
                .FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId);
        }
        catch (Exception ex)
        {
            throw new AppException("DbReadFailed", ex);
        }
    }

    public async Task AddMemberAsync(ProjectMember member)
    {
        try
        {
            await _context.ProjectMembers.AddAsync(member);
        }
        catch (Exception ex)
        {
            throw new AppException("DbAddFailed", ex);
        }
    }

    public void RemoveMember(ProjectMember member)
    {
        try
        {
            _context.ProjectMembers.Remove(member);
        }
        catch (Exception ex)
        {
            throw new AppException("DbDeleteFailed", ex);
        }
    }
}