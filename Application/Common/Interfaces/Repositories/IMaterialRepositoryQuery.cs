using Domain.Entities.Classification;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Material (Lesen)
/// </summary>
public interface IMaterialRepositoryQuery : ITranslationRepositoryQuery<Material, MaterialTranslation>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}