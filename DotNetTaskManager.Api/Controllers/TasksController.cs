
using System.Security.Claims;
using DotNetTaskManager.Application.DTOs.Tasks;
using DotNetTaskManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetTaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        try
        {
            var result = await _taskService.CreateAsync(
                ownerId.Value, request, cancellationToken);

            if (result == null)
                return NotFound(new { message = "Project not found." });

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetAllByProject(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _taskService.GetAllByProjectAsync(
            projectId, ownerId.Value, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _taskService.GetByIdAsync(
            id, ownerId.Value, cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        try
        {
            var result = await _taskService.UpdateAsync(
                id, ownerId.Value, request, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _taskService.DeleteAsync(
            id, ownerId.Value, cancellationToken);

        if (!result)
            return NotFound();

        return NoContent();
    }

    private Guid? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userId, out var parsedUserId)
            ? parsedUserId
            : null;
    }
}
