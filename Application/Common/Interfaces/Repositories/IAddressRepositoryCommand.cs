using Domain.Entities.Customers;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IAddressRepositoryCommand : IGenericRepositoryCommand<Address>
{
    Task SetDefaultAsync(
        Guid addressId,
        Guid ownerId,
        AddressOwnerType ownerType,
        CancellationToken cancellationToken = default);

    Task RemoveDefaultAsync(
        Guid ownerId,
        AddressOwnerType ownerType,
        CancellationToken cancellationToken = default);
}
