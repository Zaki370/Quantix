using MediatR;

namespace Application.Features.Warehouse.Commads.DeleteWarehouse;

public sealed record DeleteWarehouseCommand(Guid Id) : IRequest<bool>;
