using Domain.Interfaces;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface ITranslationRepositoryQuery<TEntity, TTranslation>
    : IGenericRepositoryQuery<TEntity>
    where TEntity : class, IHasTranslations<TTranslation>
    where TTranslation : class
{
    Task<TEntity?> GetByIdWithTranslationAsync(
        Guid id,
        Language language,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> GetAllWithTranslationAsync(
        Language language,
        CancellationToken cancellationToken = default);
}
