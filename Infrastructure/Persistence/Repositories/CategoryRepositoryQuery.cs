using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class CategoryRepositoryQuery : TranslationRepositoryQuery<Category, CategoryTranslation>,
      ICategoryRepositoryQuery
{
    public CategoryRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name, Language language, CancellationToken cancellationToken = default)
    {
        return await _context.CategoryTranslations
            .AsNoTracking()
            .AnyAsync(t => t.Name == name && t.Language == language, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
    string name,
    Language language,
    CancellationToken cancellationToken = default,
    Guid? excludeCategoryId = null)
    {
        return await _context.CategoryTranslations
            .AsNoTracking()
            .AnyAsync(t =>
                t.Name == name &&
                t.Language == language &&
                (excludeCategoryId == null || t.CategoryId != excludeCategoryId),
                cancellationToken);
    }
}
