using Domain.Entities.Identity;

namespace Application.Common.Interfaces.Repositories;

public interface IPasswordResetTokenRepositoryCommand : IGenericRepositoryCommand<PasswordResetToken>
{
    //Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken = default);
    //Task UpdateAsync(PasswordResetToken token, CancellationToken cancellationToken = default);
    Task DeleteExpiredByEmailAsync(string email, CancellationToken cancellationToken = default);
}