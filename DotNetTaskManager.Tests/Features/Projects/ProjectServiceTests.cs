
using DotNetTaskManager.Application.DTOs.Projects;
using DotNetTaskManager.Application.Features.Projects;
using DotNetTaskManager.Application.Interfaces;
using DotNetTaskManager.Domain.Entities;
using Moq;

namespace DotNetTaskManager.Tests.Features.Projects;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _projectRepositoryMock;
    private readonly ProjectService _projectService;

    public ProjectServiceTests()
    {
        _projectRepositoryMock = new Mock<IProjectRepository>();

        _projectService = new ProjectService(
            _projectRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProjectAndReturnResponse()
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        var request = new CreateProjectRequest
        {
            Name = "  My Test Project  ",
            Description = "  Project description  "
        };

        // Act
        var result = await _projectService.CreateAsync(ownerId, request);

        // Assert
        Assert.Equal("My Test Project", result.Name);
        Assert.Equal("Project description", result.Description);
        Assert.Equal(ownerId, result.OwnerId);

        _projectRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<Project>(p =>
                    p.Name == "My Test Project" &&
                    p.OwnerId == ownerId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _projectRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }


    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenProjectDoesNotExist()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        var request = new UpdateProjectRequest
        {
            Name = "Updated Project",
            Description = "Updated description"
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId,
                ownerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        // Act
        var result = await _projectService.UpdateAsync(
            projectId,
            ownerId,
            request);

        // Assert
        Assert.Null(result);

        _projectRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }


    [Fact]
    public async Task DeleteAsync_ShouldDeleteProject_WhenProjectExists()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        var project = new Project
        {
            Id = projectId,
            Name = "Test Project",
            OwnerId = ownerId
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId,
                ownerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        // Act
        var result = await _projectService.DeleteAsync(
            projectId,
            ownerId);

        // Assert
        Assert.True(result);

        _projectRepositoryMock.Verify(
            x => x.Delete(project),
            Times.Once);

        _projectRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }


    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenProjectDoesNotExist()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId,
                ownerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        // Act
        var result = await _projectService.DeleteAsync(
            projectId,
            ownerId);

        // Assert
        Assert.False(result);

        _projectRepositoryMock.Verify(
            x => x.Delete(It.IsAny<Project>()),
            Times.Never);

        _projectRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }


    [Fact]
    public async Task UpdateAsync_ShouldUpdateProject_WhenProjectExists()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        var project = new Project
        {
            Id = projectId,
            Name = "Old Project",
            Description = "Old description",
            OwnerId = ownerId
        };

        var request = new UpdateProjectRequest
        {
            Name = "  New Project  ",
            Description = "  New description  "
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId,
                ownerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        // Act
        var result = await _projectService.UpdateAsync(
            projectId,
            ownerId,
            request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Project", result.Name);
        Assert.Equal("New description", result.Description);
        Assert.Equal(projectId, result.Id);

        _projectRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnProjectsForOwner()
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        var projects = new List<Project>
    {
        new Project
        {
            Id = Guid.NewGuid(),
            Name = "Project One",
            OwnerId = ownerId
        },
        new Project
        {
            Id = Guid.NewGuid(),
            Name = "Project Two",
            OwnerId = ownerId
        }
    };

        _projectRepositoryMock
            .Setup(x => x.GetAllByOwnerIdAsync(
                ownerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(projects);

        // Act
        var result = await _projectService.GetAllAsync(ownerId);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Project One", result[0].Name);
        Assert.Equal("Project Two", result[1].Name);
        Assert.All(result, project => Assert.Equal(ownerId, project.OwnerId));
    }


    [Fact]
    public async Task GetByIdAsync_ShouldReturnProject_WhenProjectExists()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        var project = new Project
        {
            Id = projectId,
            Name = "My Project",
            Description = "Project description",
            OwnerId = ownerId
        };

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId,
                ownerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        // Act
        var result = await _projectService.GetByIdAsync(
            projectId,
            ownerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(projectId, result.Id);
        Assert.Equal(ownerId, result.OwnerId);
        Assert.Equal("My Project", result.Name);
        Assert.Equal("Project description", result.Description);
    }


    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenProjectDoesNotExist()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        _projectRepositoryMock
            .Setup(x => x.GetByIdForOwnerAsync(
                projectId,
                ownerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        // Act
        var result = await _projectService.GetByIdAsync(
            projectId,
            ownerId);

        // Assert
        Assert.Null(result);
    }


}
