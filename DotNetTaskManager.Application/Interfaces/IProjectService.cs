
using DotNetTaskManager.Application.DTOs.Projects;

namespace DotNetTaskManager.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectResponse> CreateAsync(
        Guid ownerId,
        CreateProjectRequest request,
        CancellationToken cancellationToken = default);

    Task<List<ProjectResponse>> GetAllAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<ProjectResponse?> GetByIdAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<ProjectResponse?> UpdateAsync(
        Guid projectId,
        Guid ownerId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default);
}
