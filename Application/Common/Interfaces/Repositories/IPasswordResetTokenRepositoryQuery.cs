using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface IPasswordResetTokenRepositoryQuery : IGenericRepositoryQuery<PasswordResetToken>
{
    Task<PasswordResetToken?> GetValidTokenAsync(string token, CancellationToken cancellationToken = default);
}