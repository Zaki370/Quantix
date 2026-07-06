using Domain.Entities.Customers;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IAddressRepositoryQuery : IGenericRepositoryQuery<Address>
{
    Task<IEnumerable<Address>> GetByOwnerAsync(
        Guid ownerId,
        AddressOwnerType ownerType,
        CancellationToken cancellationToken = default);
}
