using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskTracker.Application.Interfaces;
using TaskTracker.Contracts.Requests;
using TaskTracker.Contracts.Responses;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Models;

namespace TaskTracker.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RemarksController : ControllerBase
{
    private readonly IRemarkService _remarkService;

    public RemarksController(IRemarkService remarkService)
    {
        _remarkService = remarkService;
    }

    /// <summary>
    /// Add new remark to task.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRemarkRequest request)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);

            var remark = await _remarkService.AddRemarkAsync(request.TaskId, request.Text, userId);

            return CreatedAtAction(nameof(GetByTask), new { taskId = request.TaskId }, new RemarkDto
            {
                Id = remark.Id,
                Text = remark.Text,
                CreatedAt = remark.CreatedAt,
                UserId = remark.UserId,
                UserLogin = remark.User.Login,
                IsProcessAdmin = remark.ProjectTask.Project.UserId == userId
            });
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    /// <summary>
    /// Get all task remarks.
    /// </summary>
    [HttpGet("task/{taskId}")]
    public async Task<IActionResult> GetByTask(int taskId)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var remarks = await _remarkService.GetByTaskIdAsync(taskId, userId);
            var dtos = remarks.Select(r => new RemarkDto
            {
                Id = r.Id,
                Text = r.Text,
                CreatedAt = r.CreatedAt,
                UserId = r.UserId,
                UserLogin = r.User.Login,

                IsProcessAdmin = r.ProjectTask.Project.UserId == r.UserId
            }).ToList();
            return Ok(dtos);
        }
        catch (Exception ex)
        {
            return ToErrorResponse(ex);
        }
    }

    /// <summary>
    /// Delete remark.
    /// </summary>
    [HttpDelete("{remarkId}")]
    public async Task<IActionResult> Delete(int remarkId)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            await _remarkService.DeleteRemarkAsync(remarkId, userId);
            return NoContent();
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
            AppException appEx when appEx.UserMessage == "RemarkNotFound"
                => NotFound(new ErrorResponse { TranslationKey = appEx.UserMessage }),
            AppException appEx
                => BadRequest(new ErrorResponse { TranslationKey = appEx.UserMessage }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse { TranslationKey = "UnexpectedError" })
        };
    }
}