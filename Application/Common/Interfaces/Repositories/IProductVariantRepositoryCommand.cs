using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Command repository für ProductVariant (Schreiben)
/// </summary>
public interface IProductVariantRepositoryCommand : IGenericRepositoryCommand<ProductVariant>
{
}