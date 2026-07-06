using Microsoft.EntityFrameworkCore;
using Domain.Enums;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Domain.Entities.Identity;

namespace Infrastructure.Persistence.Repositories;

public class UserRepositoryCommand : GenericRepositoryCommand<User>, IUserRepositoryCommand
{
    public UserRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }

    public async Task UpdateLastLoginAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbSet.FindAsync(new object[] { userId }, cancellationToken);
        if (user != null)
        {
            user.LastLoginAt = DateTime.UtcNow;
            _dbSet.Update(user);
        }
    }

    public async Task UpdateMfaSecretAsync(
        Guid userId,
        string? secretKey,
        MfaMethod method,
        CancellationToken cancellationToken = default)
    {
        var user = await _dbSet.FindAsync(new object[] { userId }, cancellationToken);
        if (user != null)
        {
            user.MfaSecretKey = secretKey;
            user.MfaMethod = method;
            _dbSet.Update(user);
        }
    }

    public async Task EnableMfaAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbSet.FindAsync(new object[] { userId }, cancellationToken);
        if (user != null)
        {
            user.IsMfaEnabled = true;
            _dbSet.Update(user);
        }
    }

    public async Task DisableMfaAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbSet.FindAsync(new object[] { userId }, cancellationToken);
        if (user != null)
        {
            user.IsMfaEnabled = false;
            user.MfaSecretKey = null;
            user.MfaMethod = MfaMethod.None;
            _dbSet.Update(user);
        }
    }
}