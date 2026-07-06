using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ShippingClassRepositoryQuery : GenericRepositoryQuery<ShippingClass>, IShippingClassRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public ShippingClassRepositoryQuery(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    { 
        //return await _context.ShippingClasses.AnyAsync(s => s.Name == name, cancellationToken);
        throw new NotImplementedException(nameof(ExistsByNameAsync));
    }
}