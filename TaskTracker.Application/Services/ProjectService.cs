using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Models;
using TaskTracker.Domain.Common;
using TaskTracker.Contracts.Requests;

namespace TaskTracker.Application.Services;

// Service for ProjectsViewModel (CRUD with Project)
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;    // Abstraction for Project data access (Infrastructure layer)
    private readonly IUserRepository _userRepository;
    private readonly ILoggerService _logger;

    public ProjectService(
        IProjectRepository repository,
        IUserRepository userRepository,
        ILoggerService logger)
    {
        _repository = repository;
        _userRepository = userRepository;
        _logger = logger;
    }
    
    // Create
    public async Task<Project> CreateProjectAsync(string name, string? description, int userId)
    {
        // Valid project name 
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("ProjectNameEmpty");
        if (await _repository.ExistsAsync(name.Trim(), userId))
            throw new DomainException("ProjectNameAlreadyExists");
        var project = new Project
        {
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            UserId = userId,    // Assign to current user
            CreatedAt = DateTime.Now
        };

        await _repository.AddAsync(project);
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Adding new project with id: {projectId} for user with id: {projectUserId}", project.Id, project.UserId);
        return project;
    }

    // Read
    public async Task<List<ProjectDto>> GetUserProjectsAsync(int userId)
    {
        var projects = await _repository.GetUserProjectsAsync(userId);

        return projects.Select(p => new ProjectDto  // Mapping Project to ProjectDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            IsProcessAdmin = p.UserId == userId
        }).ToList();
    }

    public async Task<Project?> GetByIdAsync(int projectId)
    {
        return await _repository.GetByIdAsync(projectId);
    }

    // Update
    public async Task UpdateProjectAsync(
        int projectId,
        string? name,
        string? description,
        int userId)
    {
        var project = await _repository.GetByIdAsync(projectId);
        if (project == null)
            throw new AppException("ProjectNotFound");

        // Only owner can modify
        if (project.UserId != userId)
            throw new AppException("AccessDenied");

        // Update Name
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new AppException("ProjectNameEmpty");
        }
        else
        {
            var newName = name.Trim();
            if (project.Name != newName)
            {
                _logger.LogInformation(
                    "Project updated: Id={ProjectId}, UserId={UserId}, Name: '{Old}' -> '{New}'",
                    project.Id, project.UserId, project.Name, newName);
                project.Name = newName;
            }
        }

        // Update Description
        if (description != null)
        {
            var newDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            if (project.Description != newDescription)
            {
                _logger.LogInformation(
                    "Project updated: Id={ProjectId}, UserId={UserId}, Description changed",
                    project.Id, project.UserId);
                project.Description = newDescription;
            }
        }

        await _repository.SaveChangesAsync();
    }

    // Delete
    public async Task DeleteProjectAsync(int projectId, int userId)
    {
        var project = await _repository.GetByIdAsync(projectId);
        if (project == null)
            throw new AppException("ProjectNotFound");

        // Only owner can delete
        if (project.UserId != userId)
            throw new AppException("AccessDenied");

        _repository.Remove(project);
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Deleting project with id: {projectId} by user with id: {projectUserId}", project.Id, project.UserId);
    }

    public async Task<List<ProjectMemberDto>> GetProjectMembersAsync(int projectId, int actingUserId)
    {
        if (!await _repository.IsUserProjectAdminAsync(projectId, actingUserId))
            throw new AppException("AccessDenied");

        var project = await _repository.GetByIdAsync(projectId)
            ?? throw new AppException("ProjectNotFound");

        var owner = await _userRepository.GetByIdAsync(project.UserId)
            ?? throw new AppException("UserNotFound");

        var list = new List<ProjectMemberDto>
        {
            new()
            {
                UserId = owner.Id,
                Login = owner.Login,
                IsProcessAdmin = true
            }
        };

        foreach (var m in await _repository.GetMembersForProjectAsync(projectId))
        {
            list.Add(new ProjectMemberDto
            {
                UserId = m.UserId,
                Login = m.User.Login,
                IsProcessAdmin = false
            });
        }

        return list;
    }

    public async Task AddProjectMemberByLoginAsync(int projectId, string memberLogin, int actingUserId)
    {
        if (!await _repository.IsUserProjectAdminAsync(projectId, actingUserId))
            throw new AppException("AccessDenied");

        var project = await _repository.GetByIdAsync(projectId)
            ?? throw new AppException("ProjectNotFound");

        if (string.IsNullOrWhiteSpace(memberLogin))
            throw new AppException("EnterLogin");

        var user = await _userRepository.GetByLoginAsync(memberLogin.Trim());
        if (user == null)
            throw new AppException("UserNotFound");

        if (user.Id == project.UserId)
            throw new AppException("MemberAlreadyInProject");

        if (await _repository.FindMemberAsync(projectId, user.Id) != null)
            throw new AppException("MemberAlreadyInProject");

        await _repository.AddMemberAsync(new ProjectMember
        {
            ProjectId = projectId,
            UserId = user.Id
        });
        await _repository.SaveChangesAsync();
        _logger.LogInformation("User {MemberId} added to project {ProjectId}", user.Id, projectId);
    }

    public async Task RemoveProjectMemberAsync(int projectId, int memberUserId, int actingUserId)
    {
        if (!await _repository.IsUserProjectAdminAsync(projectId, actingUserId))
            throw new AppException("AccessDenied");

        var project = await _repository.GetByIdAsync(projectId)
            ?? throw new AppException("ProjectNotFound");

        if (memberUserId == project.UserId)
            throw new AppException("AccessDenied");

        var member = await _repository.FindMemberAsync(projectId, memberUserId)
            ?? throw new AppException("ProjectMemberNotFound");

        _repository.RemoveMember(member);
        await _repository.SaveChangesAsync();
        _logger.LogInformation("User {MemberId} removed from project {ProjectId}", memberUserId, projectId);
    }

    public async Task<ProjectDto?> GetProjectDtoForUserAsync(int projectId, int userId)
    {
        if (!await _repository.UserHasAccessToProjectAsync(projectId, userId))
            return null;

        var p = await _repository.GetByIdAsync(projectId);
        if (p == null)
            return null;

        return new ProjectDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            IsProcessAdmin = p.UserId == userId
        };
    }
}
