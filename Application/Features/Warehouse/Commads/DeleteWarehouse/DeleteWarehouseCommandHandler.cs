using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Warehouse.Commads.DeleteWarehouse;

public sealed class DeleteWarehouseCommandHandler
    : IRequestHandler<DeleteWarehouseCommand, bool>
{
    private readonly IWarehouseRepositoryQuery _warehouseQuery;
    private readonly IWarehouseRepositoryCommand _warehouseCommand;
    private readonly IUnitOfWork _uow;

    public DeleteWarehouseCommandHandler(
        IWarehouseRepositoryQuery warehouseQuery,
        IWarehouseRepositoryCommand warehouseCommand,
        IUnitOfWork uow)
    {
        _warehouseQuery = warehouseQuery;
        _warehouseCommand = warehouseCommand;
       _uow = uow;
    }

    public async Task<bool> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _warehouseQuery.GetByIdAsync(request.Id, cancellationToken);
        if (warehouse is null)
            throw new NotFoundException(ErrorCode.WAREHOUSE_NOT_FOUND);

        // Warehouse löschen
        _warehouseCommand.Delete(warehouse, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}

