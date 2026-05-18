using TaskTracker.Contracts.Requests;

namespace TaskTracker.Application.ApiInterfaces;

/// <summary>
/// A service providing project-related API operations.
/// </summary>
public interface IProjectApiService
{
    Task<ProjectDto> CreateProjectAsync(string name, string? description);

    Task<List<ProjectDto>> GetProjectsAsync();

    Task<List<ProjectDto>> GetUserProjectsAsync();

    Task DeleteProjectAsync(int id);

    Task UpdateProjectAsync(int projectId, string name, string? description);

    Task<List<ProjectMemberDto>> GetProjectMembersAsync(int projectId);

    Task AddProjectMemberAsync(int projectId, string login);

    Task RemoveProjectMemberAsync(int projectId, int memberUserId);
}
