using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Command repository für Product (Schreiben)
/// </summary>
public interface IProductRepositoryCommand : IGenericRepositoryCommand<Product>
{
    // später kommen hier Domain-spezifische Commands rein
}