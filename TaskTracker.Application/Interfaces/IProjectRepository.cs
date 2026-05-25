using TaskTracker.Domain.Models;
using TaskTracker.Contracts.Requests;

namespace TaskTracker.Application.Interfaces;

// Abstraction for connecting the Application layer with Infrastructure (CRUD for Project model)
public interface IProjectRepository
{
    Task AddAsync(Project project);
    Task<Project?> GetByIdAsync(int id);
    Task<List<Project>> GetUserProjectsAsync(int userId);
    Task SaveChangesAsync();
    void Remove(Project project);
    Task<bool> ExistsAsync(string name, int userId);

    Task<bool> UserHasAccessToProjectAsync(int projectId, int userId);
    Task<bool> IsUserProjectAdminAsync(int projectId, int userId);
    Task<bool> IsValidAssigneeForProjectAsync(int projectId, int assigneeUserId);
    Task<List<ProjectMemberDto>> GetMembersForProjectAsync(int projectId);
    Task<ProjectMember?> FindMemberAsync(int projectId, int userId);
    Task AddMemberAsync(ProjectMember member);
    void RemoveMember(ProjectMember member);
}
