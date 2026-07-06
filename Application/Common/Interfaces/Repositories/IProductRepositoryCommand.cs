using Domain.Entities.Catalog;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Command repository für Product (Schreiben)
/// </summary>
public interface IProductRepositoryCommand : IGenericRepositoryCommand<Product>
{
}