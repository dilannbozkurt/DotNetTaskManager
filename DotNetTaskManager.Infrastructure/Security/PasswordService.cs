
using DotNetTaskManager.Application.Interfaces;
using DotNetTaskManager.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace DotNetTaskManager.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string HashPassword(string password)
    {
        var user = new User();

        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(string hashedPassword, string password)
    {
        var user = new User();

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            hashedPassword,
            password
        );

        return result != PasswordVerificationResult.Failed;
    }
}
