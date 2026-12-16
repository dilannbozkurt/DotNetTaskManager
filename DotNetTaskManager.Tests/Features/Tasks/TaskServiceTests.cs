
using DotNetTaskManager.Application.DTOs.Tasks;
using DotNetTaskManager.Application.Features.Tasks;
using DotNetTaskManager.Application.Interfaces;
using DotNetTaskManager.Domain.Entities;
using Moq;

namespace DotNetTaskManager.Tests.Features.Tasks;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _taskRepositoryMock;
    private readonly Mock<IProjectRepository> _projectRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;

    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _taskRepositoryMock = new Mock<ITaskRepository>();
        _projectRepositoryMock = new Mock<IProjectRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _taskService = new TaskService(
            _taskRepositoryMock.Object,
            _projectRepositoryMock.Object,
            _userRepositoryMock.Object);
    }

    // 1. Görev başarıyla oluşturulmalı.
    [Fact]
    public async Task CreateAsync_ShouldCreateTask_WhenProjectExists()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            OwnerId = ownerId
        };

        var request = new CreateTaskRequest
        {
            Title = "  Test Task  ",
            Description = "  Task description  ",
            ProjectId = projectId,
            Priority = "High"
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        // Act
        var result = await _taskService.CreateAsync(ownerId, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Task", result.Title);
        Assert.Equal("Task description", result.Description);
        Assert.Equal(projectId, result.ProjectId);
        Assert.Equal("Todo", result.Status);
        Assert.Equal("High", result.Priority);

        _taskRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<TaskItem>(t =>
                    t.Title == "Test Task" &&
                    t.ProjectId == projectId &&
                    t.Status == "Todo"),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _taskRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 2. Proje yoksa görev oluşturulmamalı.
    [Fact]
    public async Task CreateAsync_ShouldReturnNull_WhenProjectDoesNotExist()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var request = new CreateTaskRequest
        {
            Title = "Test Task",
            ProjectId = projectId,
            Priority = "Medium"
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        // Act
        var result = await _taskService.CreateAsync(ownerId, request);

        // Assert
        Assert.Null(result);

        _taskRepositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<TaskItem>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _taskRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // 3. Olmayan kullanıcıya görev atanmamalı.
    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenAssigneeDoesNotExist()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var assigneeId = Guid.NewGuid();

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            OwnerId = ownerId
        };

        var request = new CreateTaskRequest
        {
            Title = "Test Task",
            ProjectId = projectId,
            AssignedToId = assigneeId,
            Priority = "Medium"
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(
                assigneeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _taskService.CreateAsync(ownerId, request));

        _taskRepositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<TaskItem>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // 4. Pasif kullanıcıya görev atanmamalı.
    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenAssigneeIsInactive()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var assigneeId = Guid.NewGuid();

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            OwnerId = ownerId
        };

        var inactiveUser = new User
        {
            Id = assigneeId,
            FullName = "Inactive User",
            Email = "inactive@example.com",
            IsActive = false
        };

        var request = new CreateTaskRequest
        {
            Title = "Test Task",
            ProjectId = projectId,
            AssignedToId = assigneeId,
            Priority = "Medium"
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(
                assigneeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inactiveUser);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _taskService.CreateAsync(ownerId, request));
    }

    // 5. Projeye ait görevler listelenmeli.
    [Fact]
    public async Task GetAllByProjectAsync_ShouldReturnTasks()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var tasks = new List<TaskItem>
        {
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Task One",
                ProjectId = projectId
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Task Two",
                ProjectId = projectId
            }
        };

        _taskRepositoryMock
            .Setup(x => x.GetAllByProjectForOwnerAsync(
                projectId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tasks);

        // Act
        var result = await _taskService.GetAllByProjectAsync(
            projectId, ownerId);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Task One", result[0].Title);
        Assert.Equal("Task Two", result[1].Title);
        Assert.All(result, task => Assert.Equal(projectId, task.ProjectId));
    }

    // 6. Görev ID ile bulunmalı.
    [Fact]
    public async Task GetByIdAsync_ShouldReturnTask_WhenTaskExists()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var task = new TaskItem
        {
            Id = taskId,
            Title = "Test Task",
            Description = "Task description",
            ProjectId = projectId,
            Status = "InProgress",
            Priority = "High"
        };

        _taskRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                taskId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        // Act
        var result = await _taskService.GetByIdAsync(taskId, ownerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(taskId, result.Id);
        Assert.Equal("Test Task", result.Title);
        Assert.Equal("InProgress", result.Status);
        Assert.Equal("High", result.Priority);
    }

    // 7. Olmayan görev için null dönmeli.
    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        _taskRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                taskId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _taskService.GetByIdAsync(taskId, ownerId);

        // Assert
        Assert.Null(result);
    }

    // 8. Var olan görev güncellenmeli.
    [Fact]
    public async Task UpdateAsync_ShouldUpdateTask_WhenTaskExists()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var task = new TaskItem
        {
            Id = taskId,
            Title = "Old Task",
            Description = "Old description",
            ProjectId = projectId,
            Status = "Todo",
            Priority = "Low"
        };

        var request = new UpdateTaskRequest
        {
            Title = "  Updated Task  ",
            Description = "  Updated description  ",
            Status = "Done",
            Priority = "High"
        };

        _taskRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                taskId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        // Act
        var result = await _taskService.UpdateAsync(
            taskId, ownerId, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Task", result.Title);
        Assert.Equal("Updated description", result.Description);
        Assert.Equal("Done", result.Status);
        Assert.Equal("High", result.Priority);

        _taskRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 9. Olmayan görev güncellenmemeli.
    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        var request = new UpdateTaskRequest
        {
            Title = "Updated Task",
            Status = "Done",
            Priority = "High"
        };

        _taskRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                taskId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _taskService.UpdateAsync(
            taskId, ownerId, request);

        // Assert
        Assert.Null(result);

        _taskRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // 10. Var olan görev silinmeli.
    [Fact]
    public async Task DeleteAsync_ShouldDeleteTask_WhenTaskExists()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        var task = new TaskItem
        {
            Id = taskId,
            Title = "Test Task",
            ProjectId = Guid.NewGuid()
        };

        _taskRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                taskId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        // Act
        var result = await _taskService.DeleteAsync(taskId, ownerId);

        // Assert
        Assert.True(result);

        _taskRepositoryMock.Verify(
            x => x.Delete(task),
            Times.Once);

        _taskRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 11. Olmayan görev silinmemeli.
    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenTaskDoesNotExist()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        _taskRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                taskId, ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _taskService.DeleteAsync(taskId, ownerId);

        // Assert
        Assert.False(result);

        _taskRepositoryMock.Verify(
            x => x.Delete(It.IsAny<TaskItem>()),
            Times.Never);

        _taskRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
