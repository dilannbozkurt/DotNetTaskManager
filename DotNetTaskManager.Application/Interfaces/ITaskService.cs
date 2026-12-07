
using DotNetTaskManager.Application.DTOs.Tasks;

namespace DotNetTaskManager.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse?> CreateAsync(
        Guid ownerId,
        CreateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<List<TaskResponse>> GetAllByProjectAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> GetByIdAsync(
        Guid taskId,
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> UpdateAsync(
        Guid taskId,
        Guid ownerId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid taskId,
        Guid ownerId,
        CancellationToken cancellationToken = default);
}
