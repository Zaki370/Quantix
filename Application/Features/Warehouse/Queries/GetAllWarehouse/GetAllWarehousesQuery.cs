using Application.Dtos;
using Application.Features.Unit.Dtos;
using Application.Features.Warehouse.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Warehouse.Queries.GetAllWarehouse;

public sealed record GetAllWarehousesQuery(Language Language)
    : IRequest<List<WarehouseResponseDto>>;

