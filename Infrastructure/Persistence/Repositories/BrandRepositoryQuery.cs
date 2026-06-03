using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class BrandRepositoryQuery : GenericRepositoryQuery<Brand>, IBrandRepositoryQuery
{ 
    public BrandRepositoryQuery(ApplicationDbContext context) : base(context)
    {
        
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.BrandTranslations
            .AsNoTracking()
            .AnyAsync(t => t.Name == name, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, Language language, CancellationToken cancellationToken = default, Guid? excludeBrandId = null)
    {
        return await _context.BrandTranslations
            .AsNoTracking()
            .AnyAsync(t =>
                t.Name == name &&
                t.Language == language &&
                (excludeBrandId == null || t.BrandId != excludeBrandId),
                cancellationToken);
    }

}