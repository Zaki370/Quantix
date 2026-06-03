using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Warehouse.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Warehouse.Queries.GetWarehouseById;

public class GetWarehouseByIdQueryHandler
    : IRequestHandler<GetWarehouseByIdQuery, WarehouseResponseDto>
{
    private readonly IWarehouseRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetWarehouseByIdQueryHandler(
        IWarehouseRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<WarehouseResponseDto> Handle(
        GetWarehouseByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.WAREHOUSE_NOT_FOUND);

        return _mapper.Map<WarehouseResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
