
using DotNetTaskManager.Application.DTOs.Auth;
using DotNetTaskManager.Application.Interfaces;
using DotNetTaskManager.Domain.Entities;
using DotNetTaskManager.Domain.Constants;

namespace DotNetTaskManager.Application.Features.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _userRepository.GetByEmailAsync(
            email,
            cancellationToken
        );

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "This email address is already registered."
            );
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordService.HashPassword(request.Password),
            Role = UserRoles.User,
            IsActive = true
        };

        await _userRepository.AddAsync(user, cancellationToken);

        await _userRepository.SaveChangesAsync(cancellationToken);

        var token = _tokenService.GenerateToken(
            user.Id,
            user.Email,
            user.Role
        );

        return new AuthResponse
        {
            Token = token,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<AuthResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(
            email,
            cancellationToken
        );

        if (user == null || !user.IsActive)
        {
            return null;
        }

        var isPasswordValid = _passwordService.VerifyPassword(
            user.PasswordHash,
            request.Password
        );

        if (!isPasswordValid)
        {
            return null;
        }

        var token = _tokenService.GenerateToken(
            user.Id,
            user.Email,
            user.Role
        );

        return new AuthResponse
        {
            Token = token,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }
}
