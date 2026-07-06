using Domain.Entities.Industrial;

namespace Application.Common.Interfaces.Repositories;

public interface IProductIndustrialCertificateRepositoryQuery : IGenericRepositoryQuery<ProductIndustrialCertificate>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
