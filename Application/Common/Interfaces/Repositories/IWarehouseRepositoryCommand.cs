using Domain.Entities.Inventory;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Command repository für Warehouse (Schreiben)
/// </summary>
public interface IWarehouseRepositoryCommand : IGenericRepositoryCommand<Warehouse>
{
    
}