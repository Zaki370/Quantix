using Domain.Entities.Customers;

namespace Application.Common.Interfaces.Repositories;

public interface IPhoneNumberRepositoryQuery : IGenericRepositoryQuery<PhoneNumber>
{
    Task<PhoneNumber?> GetPrimaryByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<PhoneNumber>> GetAllByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid ownerId, string number, CancellationToken cancellationToken = default);

    Task<PhoneNumber?> GetByNumberAsync(Guid ownerId, string number, CancellationToken ct);
}
