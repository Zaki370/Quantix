using Application.Common.Interfaces.Repositories;
using Domain.Entities.Customers;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AddressRepositoryCommand
    : GenericRepositoryCommand<Address>, IAddressRepositoryCommand
{
    public AddressRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task RemoveDefaultAsync(
        Guid ownerId,
        AddressOwnerType ownerType,
        CancellationToken cancellationToken = default)
    {
        var addresses = await _context.Addresses
            .Where(a => a.OwnerId == ownerId &&
                        a.OwnerType == ownerType &&
                        a.IsDefault)
            .ToListAsync(cancellationToken);

        foreach (var address in addresses)
        {
            address.IsDefault = false;
            _context.Addresses.Update(address);
        }
    }

    public async Task SetDefaultAsync(
        Guid addressId,
        Guid ownerId,
        AddressOwnerType ownerType,
        CancellationToken cancellationToken = default)
    {
        // 1) Remove default from all other addresses
        await RemoveDefaultAsync(ownerId, ownerType, cancellationToken);

        // 2) Set new default
        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId, cancellationToken);

        if (address != null)
        {
            address.IsDefault = true;
            _context.Addresses.Update(address);
        }
    }
}
