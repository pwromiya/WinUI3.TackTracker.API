using TaskTracker.Domain.Models;
using TaskTracker.Contracts.Requests;

namespace TaskTracker.Application.Interfaces;

// Interface for CRUD with Project
public interface IProjectService
{
    Task<Project> CreateProjectAsync(string name, string? description, int userId);
    Task<List<ProjectDto>> GetUserProjectsAsync(int userId);
    Task<Project?> GetByIdAsync(int projectId);
    Task UpdateProjectAsync(int projectId, string? name, string? description, int userId);
    Task DeleteProjectAsync(int projectId, int userId);

    Task<List<ProjectMemberDto>> GetProjectMembersAsync(int projectId, int actingUserId);
    Task AddProjectMemberByLoginAsync(int projectId, string memberLogin, int actingUserId);
    Task RemoveProjectMemberAsync(int projectId, int memberUserId, int actingUserId);
    Task<ProjectDto?> GetProjectDtoForUserAsync(int projectId, int userId);
}