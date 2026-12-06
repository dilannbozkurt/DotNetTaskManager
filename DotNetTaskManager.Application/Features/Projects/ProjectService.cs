
using DotNetTaskManager.Application.DTOs.Projects;
using DotNetTaskManager.Application.Interfaces;
using DotNetTaskManager.Domain.Entities;

namespace DotNetTaskManager.Application.Features.Projects;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectResponse> CreateAsync(
        Guid ownerId,
        CreateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.AddAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(project);
    }

    public async Task<List<ProjectResponse>> GetAllAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllByOwnerIdAsync(
            ownerId, cancellationToken);

        return projects.Select(MapToResponse).ToList();
    }

    public async Task<ProjectResponse?> GetByIdAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdForOwnerAsync(
            projectId, ownerId, cancellationToken);

        return project == null ? null : MapToResponse(project);
    }

    public async Task<ProjectResponse?> UpdateAsync(
        Guid projectId,
        Guid ownerId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdForOwnerAsync(
            projectId, ownerId, cancellationToken);

        if (project == null)
            return null;

        project.Name = request.Name.Trim();
        project.Description = request.Description?.Trim();
        project.UpdatedAt = DateTime.UtcNow;

        await _projectRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(project);
    }

    public async Task<bool> DeleteAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdForOwnerAsync(
            projectId, ownerId, cancellationToken);

        if (project == null)
            return false;

        _projectRepository.Delete(project);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static ProjectResponse MapToResponse(Project project)
    {
        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            OwnerId = project.OwnerId,
            CreatedAt = project.CreatedAt,
            UpdatedAt = project.UpdatedAt
        };
    }
}
