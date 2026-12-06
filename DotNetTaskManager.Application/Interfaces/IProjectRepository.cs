
using DotNetTaskManager.Domain.Entities;

namespace DotNetTaskManager.Application.Interfaces;

public interface IProjectRepository
{
    Task<List<Project>> GetAllByOwnerIdAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<Project?> GetByIdForOwnerAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Project project,
        CancellationToken cancellationToken = default);

    void Delete(Project project);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
