using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class CollectionRepositoryQuery : TranslationRepositoryQuery<Collection, CollectionTranslation>,
      ICollectionRepositoryQuery
{
    public CollectionRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken = default)
        => await _context.Collections.AnyAsync(c => c.Slug == slug, cancellationToken);
}