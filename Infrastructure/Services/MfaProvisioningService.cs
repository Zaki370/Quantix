using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Identity;

namespace Infrastructure.Services;

public class MfaProvisioningService : IMfaProvisioningService
{
    private readonly IRecoveryCodeRepositoryCommand _repo;
    private readonly IRecoveryCodeRepositoryQuery _query;
    private readonly IRecoveryCodeService _recoveryCodeService;

    public MfaProvisioningService(
        IRecoveryCodeRepositoryCommand repo,
        IRecoveryCodeRepositoryQuery query,
        IRecoveryCodeService recoveryCodeService)
    {
        _repo = repo;
        _query = query;
        _recoveryCodeService = recoveryCodeService;
    }

    public async Task<List<string>> EnsureRecoveryCodesAsync(User user, CancellationToken ct)
    {
        if (!user.IsMfaEnabled)
            return new List<string>();

        var exists = await _query.HasRecoveryCodesAsync(user.Id, ct);
        if (exists)
            return new List<string>();

        return await GenerateAndStoreAsync(user.Id, ct);
    }

    public async Task<List<string>> RegenerateRecoveryCodesAsync(User user, CancellationToken ct)
    {
        if (!user.IsMfaEnabled)
            return new List<string>();

        // Remove all existing codes before issuing new ones.
        await _repo.DeleteByUserIdAsync(user.Id, ct);

        return await GenerateAndStoreAsync(user.Id, ct);
    }

    private async Task<List<string>> GenerateAndStoreAsync(Guid userId, CancellationToken ct)
    {
        var codes = _recoveryCodeService.Generate();

        var entities = codes.Select(code => new RecoveryCode
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CodeHash = _recoveryCodeService.Hash(code),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        await _repo.AddRangeAsync(entities, ct);

        return codes;
    }
}
