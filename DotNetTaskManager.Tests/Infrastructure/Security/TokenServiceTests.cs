
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DotNetTaskManager.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace DotNetTaskManager.Tests.Infrastructure.Security;

public class TokenServiceTests
{
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly TokenService _tokenService;

    private readonly string _jwtKey;

    public TokenServiceTests()
    {
        _configurationMock = new Mock<IConfiguration>();

        _jwtKey = Convert.ToBase64String(
            Enumerable.Range(0, 32)
                .Select(x => (byte)x)
                .ToArray());

        _configurationMock
            .Setup(x => x["Jwt:Key"])
            .Returns(_jwtKey);

        _configurationMock
            .Setup(x => x["Jwt:Issuer"])
            .Returns("DotNetTaskManager");

        _configurationMock
            .Setup(x => x["Jwt:Audience"])
            .Returns("DotNetTaskManagerClient");

        _tokenService = new TokenService(
            _configurationMock.Object);
    }

    // 1. Geçerli bir JWT token oluşturulmalı.
    [Fact]
    public void GenerateToken_ShouldReturnValidJwtToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "test@example.com";
        var role = "User";

        // Act
        var tokenString = _tokenService.GenerateToken(
            userId, email, role);

        // Assert
        Assert.NotNull(tokenString);
        Assert.NotEmpty(tokenString);

        var handler = new JwtSecurityTokenHandler();
        Assert.True(handler.CanReadToken(tokenString));

        var token = handler.ReadJwtToken(tokenString);

        Assert.Equal("DotNetTaskManager", token.Issuer);
        Assert.Contains(
            "DotNetTaskManagerClient",
            token.Audiences);
    }

    // 2. Token doğru kullanıcı bilgilerini içermeli.
    [Fact]
    public void GenerateToken_ShouldContainUserClaims()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "test@example.com";
        var role = "Admin";

        // Act
        var tokenString = _tokenService.GenerateToken(
            userId, email, role);

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(tokenString);

        // Assert
        Assert.Equal(
            userId.ToString(),
            token.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);

        Assert.Equal(
            email,
            token.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value);

        Assert.Equal(
            role,
            token.Claims.First(c => c.Type == ClaimTypes.Role).Value);

        Assert.NotNull(
            token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti));
    }

    // 3. Token yaklaşık 60 dakika geçerli olmalı.
    [Fact]
    public void GenerateToken_ShouldExpireAfterSixtyMinutes()
    {
        // Arrange
        var beforeGeneration = DateTime.UtcNow;

        // Act
        var tokenString = _tokenService.GenerateToken(
            Guid.NewGuid(),
            "test@example.com",
            "User");

        var afterGeneration = DateTime.UtcNow;

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(tokenString);

        // Assert
        Assert.InRange(
            token.ValidTo,
            beforeGeneration.AddMinutes(59),
            afterGeneration.AddMinutes(61));
    }

    // 4. JWT Key yoksa hata vermeli.
    [Fact]
    public void GenerateToken_ShouldThrowException_WhenJwtKeyIsMissing()
    {
        // Arrange
        _configurationMock
            .Setup(x => x["Jwt:Key"])
            .Returns((string?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => _tokenService.GenerateToken(
                Guid.NewGuid(),
                "test@example.com",
                "User"));
    }

    // 5. JWT Issuer yoksa hata vermeli.
    [Fact]
    public void GenerateToken_ShouldThrowException_WhenIssuerIsMissing()
    {
        // Arrange
        _configurationMock
            .Setup(x => x["Jwt:Issuer"])
            .Returns((string?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => _tokenService.GenerateToken(
                Guid.NewGuid(),
                "test@example.com",
                "User"));
    }

    // 6. JWT Audience yoksa hata vermeli.
    [Fact]
    public void GenerateToken_ShouldThrowException_WhenAudienceIsMissing()
    {
        // Arrange
        _configurationMock
            .Setup(x => x["Jwt:Audience"])
            .Returns((string?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => _tokenService.GenerateToken(
                Guid.NewGuid(),
                "test@example.com",
                "User"));
    }

    // 7. Token imzası doğru anahtarla doğrulanmalı.
    [Fact]
    public void GenerateToken_ShouldHaveValidSignature()
    {
        // Arrange
        var tokenString = _tokenService.GenerateToken(
            Guid.NewGuid(),
            "test@example.com",
            "User");

        var handler = new JwtSecurityTokenHandler();

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "DotNetTaskManager",
            ValidateAudience = true,
            ValidAudience = "DotNetTaskManagerClient",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(_jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        // Act
        var principal = handler.ValidateToken(
            tokenString,
            validationParameters,
            out var validatedToken);

        // Assert
        Assert.NotNull(principal);
        Assert.IsType<JwtSecurityToken>(validatedToken);

        Assert.Equal(
     "test@example.com",
     principal.FindFirst(ClaimTypes.Email)?.Value);
    }
}
