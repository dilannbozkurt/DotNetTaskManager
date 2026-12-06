
using System.Security.Claims;
using DotNetTaskManager.Application.DTOs.Projects;
using DotNetTaskManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetTaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _projectService.CreateAsync(
            ownerId.Value, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _projectService.GetAllAsync(
            ownerId.Value, cancellationToken);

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

        var result = await _projectService.GetByIdAsync(
            id, ownerId.Value, cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _projectService.UpdateAsync(
            id, ownerId.Value, request, cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _projectService.DeleteAsync(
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
