using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskTracker.Application.Interfaces;
using TaskTracker.Contracts.Requests;
using TaskTracker.Contracts.Responses;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Models;

namespace TaskTracker.API.Controllers;

/// <summary>
/// Controller for managing tasks (CRUD).
/// All endpoints require authentication.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost("project/{projectId}")]
    public async Task<IActionResult> GetByProject(
        int projectId,
        [FromBody] GetTasksRequest request)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var tasks = await _taskService.GetByProjectIdForUserAsync(
                projectId,
                userId,
                request);
            var taskDtos = tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = (int)t.Status,
                CreatedAt = t.CreatedAt,
                Deadline = t.Deadline,
                Remarks = t.Remarks.Select(r => new RemarkDto
                {
                    Id = r.Id,
                    Text = r.Text,
                    CreatedAt = r.CreatedAt,
                    UserId = r.UserId,
                    UserLogin = r.User.Login,
                    IsProcessAdmin = false
                }).ToList(),
                AssignedUserId = t.AssignedUserId,
                AssignedUserName = t.AssignedUser != null ? t.AssignedUser.Login : "Not assigned",
                Tags = t.Tags.Select(tag => new TagDto
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    ColorHex = tag.ColorHex
                }).ToList()
            }).ToList();

            return Ok(taskDtos);
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    [HttpGet("GetById/{taskId}")]
    public async Task<IActionResult> GetById(int taskId)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var dto = await _taskService.GetTaskDtoForUserAsync(taskId, userId);
            if (dto == null)
                return NotFound(new ErrorResponse { TranslationKey = "TaskNotFound" });

            return Ok(dto);
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var actingUserId = int.Parse(userIdClaim.Value);
            var actorLogin = User.FindFirst(ClaimTypes.Name)?.Value ?? "";

            var created = await _taskService.CreateTaskAsync(
                request.Title,
                request.Description,
                request.ProjectId,
                request.Status,
                request.Deadline,
                request.AssignedUserId,
                request.Tags.Select(t => new Domain.Models.Tag
                {
                    Name = t.Name,
                    ColorHex = t.ColorHex
                }).ToList(),
                actingUserId,
                actorLogin);

            var taskDto = new TaskDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                Status = (int)created.Status,
                CreatedAt = created.CreatedAt,
                Deadline = created.Deadline,
                AssignedUserId = created.AssignedUserId,
                Tags = created.Tags.Select(tag => new TagDto
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    ColorHex = tag.ColorHex
                }).ToList(),
            };

            return CreatedAtAction(nameof(GetById), new { taskId = created.Id }, taskDto);
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    [HttpPut("{taskId}")]
    public async Task<IActionResult> UpdateTask(int taskId, [FromBody] TaskDto task)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var actorLogin = User.FindFirst(ClaimTypes.Name)?.Value ?? "";

            await _taskService.UpdateTaskAsync(taskId, task, userId, actorLogin);

            return NoContent();
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    [HttpDelete("{taskId}")]
    public async Task<IActionResult> DeleteTask(int taskId)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            await _taskService.DeleteTaskAsync(taskId, userId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    [HttpGet("CanModify/{taskId}/{userId}")]
    public async Task<IActionResult> CanUserModify(int taskId, int userId)
    {
        try
        {
            var canModify = await _taskService.CanUserModifyTaskAsync(taskId, userId);
            return Ok(canModify);
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    private IActionResult ToErrorResponse(Exception ex)
    {
        return ex switch
        {
            AppException appEx when appEx.UserMessage == "AccessDenied"
                => StatusCode(StatusCodes.Status403Forbidden, new ErrorResponse { TranslationKey = appEx.UserMessage }),
            AppException appEx when appEx.UserMessage == "TaskNotFound" || appEx.UserMessage == "ProjectNotFound"
                => NotFound(new ErrorResponse { TranslationKey = appEx.UserMessage }),
            AppException appEx when appEx.UserMessage == "ProjectMemberNotFound" || appEx.UserMessage == "UserNotFound"
                => NotFound(new ErrorResponse { TranslationKey = appEx.UserMessage }),
            AppException appEx
                => BadRequest(new ErrorResponse { TranslationKey = appEx.UserMessage }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse { TranslationKey = "UnexpectedError" })
        };
    }
}
