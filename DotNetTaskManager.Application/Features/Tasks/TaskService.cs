
using DotNetTaskManager.Application.DTOs.Tasks;
using DotNetTaskManager.Application.Interfaces;
using DotNetTaskManager.Domain.Entities;

namespace DotNetTaskManager.Application.Features.Tasks;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;

    public TaskService(
        ITaskRepository taskRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
    }

    public async Task<TaskResponse?> CreateAsync(
        Guid ownerId,
        CreateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdForOwnerAsync(
            request.ProjectId, ownerId, cancellationToken);

        if (project == null)
            return null;

        await ValidateAssigneeAsync(
            request.AssignedToId, cancellationToken);

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            ProjectId = request.ProjectId,
            AssignedToId = request.AssignedToId,
            Status = "Todo",
            Priority = request.Priority,
            DueDate = request.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        await _taskRepository.AddAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(task);
    }

    public async Task<List<TaskResponse>> GetAllByProjectAsync(
        Guid projectId,
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var tasks = await _taskRepository.GetAllByProjectForOwnerAsync(
            projectId, ownerId, cancellationToken);

        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<TaskResponse?> GetByIdAsync(
        Guid taskId,
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdForOwnerAsync(
            taskId, ownerId, cancellationToken);

        return task == null ? null : MapToResponse(task);
    }

    public async Task<TaskResponse?> UpdateAsync(
        Guid taskId,
        Guid ownerId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdForOwnerAsync(
            taskId, ownerId, cancellationToken);

        if (task == null)
            return null;

        await ValidateAssigneeAsync(
            request.AssignedToId, cancellationToken);

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.AssignedToId = request.AssignedToId;
        task.Priority = request.Priority;
        task.Status = request.Status;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await _taskRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(task);
    }

    public async Task<bool> DeleteAsync(
        Guid taskId,
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdForOwnerAsync(
            taskId, ownerId, cancellationToken);

        if (task == null)
            return false;

        _taskRepository.Delete(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private async Task ValidateAssigneeAsync(
        Guid? assignedToId,
        CancellationToken cancellationToken)
    {
        if (assignedToId == null)
            return;

        var user = await _userRepository.GetByIdAsync(
            assignedToId.Value, cancellationToken);

        if (user == null || !user.IsActive)
        {
            throw new InvalidOperationException(
                "Assigned user was not found or is inactive.");
        }
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            ProjectId = task.ProjectId,
            AssignedToId = task.AssignedToId,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
