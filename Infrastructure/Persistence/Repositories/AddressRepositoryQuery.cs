using Application.Common.Interfaces.Repositories;
using Domain.Entities.Customers;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AddressRepositoryQuery
    : GenericRepositoryQuery<Address>, IAddressRepositoryQuery
{
    public AddressRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<Address>> GetByOwnerAsync(
        Guid ownerId,
        AddressOwnerType ownerType,
        CancellationToken cancellationToken = default)
    {
        return await Query
            .Where(a => a.OwnerId == ownerId
                     && a.OwnerType == ownerType
                     && a.IsActive)
            .OrderByDescending(a => a.IsDefault)
            .ToListAsync(cancellationToken);
    }
}
