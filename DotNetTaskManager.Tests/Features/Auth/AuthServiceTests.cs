
using DotNetTaskManager.Application.DTOs.Auth;
using DotNetTaskManager.Application.Features.Auth;
using DotNetTaskManager.Application.Interfaces;
using DotNetTaskManager.Domain.Entities;
using DotNetTaskManager.Domain.Constants;
using Moq;

namespace DotNetTaskManager.Tests.Features.Auth;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordService> _passwordServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;

    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordServiceMock = new Mock<IPasswordService>();
        _tokenServiceMock = new Mock<ITokenService>();

        _authService = new AuthService(
            _userRepositoryMock.Object,
            _passwordServiceMock.Object,
            _tokenServiceMock.Object);
    }

    // 1. Yeni kullanıcı başarıyla kayıt olmalı.
    [Fact]
    public async Task RegisterAsync_ShouldRegisterUser_WhenEmailIsNew()
    {
        // Arrange
        var request = new RegisterRequest
        {
            FullName = "  Test User  ",
            Email = "  TEST@EXAMPLE.COM  ",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(
                "test@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _passwordServiceMock
            .Setup(x => x.HashPassword(request.Password))
            .Returns("hashed-password");

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                It.IsAny<Guid>(),
                "test@example.com",
                UserRoles.User))
            .Returns("test-jwt-token");

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test User", result.FullName);
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal(UserRoles.User, result.Role);
        Assert.Equal("test-jwt-token", result.Token);

        _passwordServiceMock.Verify(
            x => x.HashPassword(request.Password),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<User>(u =>
                    u.FullName == "Test User" &&
                    u.Email == "test@example.com" &&
                    u.PasswordHash == "hashed-password" &&
                    u.Role == UserRoles.User &&
                    u.IsActive),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 2. Aynı e-posta ile tekrar kayıt yapılmamalı.
    [Fact]
    public async Task RegisterAsync_ShouldThrowException_WhenEmailAlreadyExists()
    {
        // Arrange
        var request = new RegisterRequest
        {
            FullName = "Another User",
            Email = "test@example.com",
            Password = "Password123!"
        };

        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Existing User",
            Email = "test@example.com",
            PasswordHash = "existing-hash"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(
                "test@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(request));

        _userRepositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<User>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _userRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _passwordServiceMock.Verify(
            x => x.HashPassword(It.IsAny<string>()),
            Times.Never);
    }

    // 3. Doğru şifreyle giriş yapılabilmeli.
    [Fact]
    public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var user = new User
        {
            Id = userId,
            FullName = "Test User",
            Email = "test@example.com",
            PasswordHash = "hashed-password",
            Role = UserRoles.User,
            IsActive = true
        };

        var request = new LoginRequest
        {
            Email = "  TEST@EXAMPLE.COM  ",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(
                "test@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordServiceMock
            .Setup(x => x.VerifyPassword(
                "hashed-password",
                request.Password))
            .Returns(true);

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                userId,
                user.Email,
                user.Role))
            .Returns("test-jwt-token");

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.UserId);
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal("Test User", result.FullName);
        Assert.Equal(UserRoles.User, result.Role);
        Assert.Equal("test-jwt-token", result.Token);

        _passwordServiceMock.Verify(
            x => x.VerifyPassword(
                "hashed-password",
                request.Password),
            Times.Once);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(
                userId,
                user.Email,
                user.Role),
            Times.Once);
    }

    // 4. Kullanıcı bulunamazsa giriş yapılmamalı.
    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "unknown@example.com",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(
                "unknown@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.Null(result);

        _passwordServiceMock.Verify(
            x => x.VerifyPassword(
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    // 5. Pasif kullanıcı giriş yapamamalı.
    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenUserIsInactive()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Inactive User",
            Email = "inactive@example.com",
            PasswordHash = "hashed-password",
            IsActive = false
        };

        var request = new LoginRequest
        {
            Email = "inactive@example.com",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(
                request.Email,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.Null(result);

        _passwordServiceMock.Verify(
            x => x.VerifyPassword(
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    // 6. Yanlış şifreyle giriş yapılmamalı.
    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenPasswordIsInvalid()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Test User",
            Email = "test@example.com",
            PasswordHash = "hashed-password",
            IsActive = true
        };

        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "WrongPassword123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(
                request.Email,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordServiceMock
            .Setup(x => x.VerifyPassword(
                user.PasswordHash,
                request.Password))
            .Returns(false);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.Null(result);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }
}
