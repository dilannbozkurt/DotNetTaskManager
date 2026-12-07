
using DotNetTaskManager.Domain.Entities;

namespace DotNetTaskManager.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    );

    Task<User?> GetByIdAsync(
    Guid userId,
    CancellationToken cancellationToken = default);

    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default
    );

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default
    );
}
