
using DotNetTaskManager.Domain.Entities;

namespace DotNetTaskManager.Application.Interfaces;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllByProjectForOwnerAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdForOwnerAsync(
        Guid taskId,
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TaskItem task,
        CancellationToken cancellationToken = default);

    void Delete(TaskItem task);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
