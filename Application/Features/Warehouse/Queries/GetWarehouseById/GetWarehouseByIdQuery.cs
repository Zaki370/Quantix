using Application.Features.Warehouse.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Warehouse.Queries.GetWarehouseById;

public sealed record GetWarehouseByIdQuery(Guid Id, Language Language)
    : IRequest<WarehouseResponseDto>;