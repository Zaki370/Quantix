using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Command repository für ProductImage (Schreiben)
/// </summary>
public interface IProductImageRepositoryCommand : IGenericRepositoryCommand<ProductImage>
{
}
