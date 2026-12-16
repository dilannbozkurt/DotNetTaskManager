
using DotNetTaskManager.Infrastructure.Security;

namespace DotNetTaskManager.Tests.Infrastructure.Security;

public class PasswordServiceTests
{
    private readonly PasswordService _passwordService;

    public PasswordServiceTests()
    {
        _passwordService = new PasswordService();
    }

    // 1. Şifre hash'lenmeli.
    [Fact]
    public void HashPassword_ShouldReturnHashedPassword()
    {
        // Arrange
        var password = "Password123!";

        // Act
        var hashedPassword = _passwordService.HashPassword(password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.NotEmpty(hashedPassword);
        Assert.NotEqual(password, hashedPassword);
    }

    // 2. Aynı şifre her seferinde farklı hash üretmeli.
    [Fact]
    public void HashPassword_ShouldGenerateDifferentHashesForSamePassword()
    {
        // Arrange
        var password = "Password123!";

        // Act
        var firstHash = _passwordService.HashPassword(password);
        var secondHash = _passwordService.HashPassword(password);

        // Assert
        Assert.NotEqual(firstHash, secondHash);
    }

    // 3. Doğru şifre doğrulanmalı.
    [Fact]
    public void VerifyPassword_ShouldReturnTrue_WhenPasswordIsCorrect()
    {
        // Arrange
        var password = "Password123!";
        var hashedPassword = _passwordService.HashPassword(password);

        // Act
        var result = _passwordService.VerifyPassword(
            hashedPassword,
            password);

        // Assert
        Assert.True(result);
    }

    // 4. Yanlış şifre reddedilmeli.
    [Fact]
    public void VerifyPassword_ShouldReturnFalse_WhenPasswordIsIncorrect()
    {
        // Arrange
        var password = "Password123!";
        var wrongPassword = "WrongPassword123!";

        var hashedPassword = _passwordService.HashPassword(password);

        // Act
        var result = _passwordService.VerifyPassword(
            hashedPassword,
            wrongPassword);

        // Assert
        Assert.False(result);
    }
}
