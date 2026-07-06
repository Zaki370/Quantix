using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TagRepositoryQuery : GenericRepositoryQuery<Tag>, ITagRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public TagRepositoryQuery(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    { 
        //return await _context.Tags.AnyAsync(t => t.Name == name, cancellationToken);
        throw new NotImplementedException(nameof(ExistsByNameAsync));
    }
}