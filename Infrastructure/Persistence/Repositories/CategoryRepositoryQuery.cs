using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class CategoryRepositoryQuery : GenericRepositoryQuery<Category>, ICategoryRepositoryQuery
{
    public CategoryRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.CategoryTranslations
        .AnyAsync(t => t.Name == name, cancellationToken);
    }
}
