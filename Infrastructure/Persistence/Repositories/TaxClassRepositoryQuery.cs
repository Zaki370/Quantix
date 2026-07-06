using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TaxClassRepositoryQuery : GenericRepositoryQuery<TaxClass>, ITaxClassRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public TaxClassRepositoryQuery(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    { 
        //return  await _context.TaxClasses.AnyAsync(t => t.Name == name, cancellationToken);
        throw new NotImplementedException(nameof(ExistsByNameAsync));
    }

    public async Task<TaxClass?> GetDefaultAsync(CancellationToken cancellationToken = default)
        => await _context.TaxClasses.FirstOrDefaultAsync(t => t.IsDefault && t.IsActive, cancellationToken);
}