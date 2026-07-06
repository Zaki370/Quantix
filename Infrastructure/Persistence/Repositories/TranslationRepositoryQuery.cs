using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TranslationRepositoryQuery<TEntity, TTranslation>
    : GenericRepositoryQuery<TEntity>,
      ITranslationRepositoryQuery<TEntity, TTranslation>
    where TEntity : class, IHasTranslations<TTranslation>
    where TTranslation : class, ITranslatable
{
    public TranslationRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<TEntity>> GetAllWithTranslationAsync(
        Language language,
        CancellationToken cancellationToken = default)
    {
        return await Query
            .Include(e => e.Translations
                .Where(t => t.Language == language))
            .ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> GetByIdWithTranslationAsync(
        Guid id,
        Language language,
        CancellationToken cancellationToken = default)
    {
        return await Query
            .Where(e => EF.Property<Guid>(e, "Id") == id)
            .Include(e => e.Translations
                .Where(t => t.Language == language))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
