using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ColorRepositoryQuery : TranslationRepositoryQuery<Color, ColorTranslation>,
      IColorRepositoryQuery
{
    public ColorRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Colors.AnyAsync(x => x.Id == id, cancellationToken);
    }
}
