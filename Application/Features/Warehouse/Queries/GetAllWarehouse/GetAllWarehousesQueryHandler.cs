using Application.Common.Interfaces.Repositories;
using Application.Features.Warehouse.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Warehouse.Queries.GetAllWarehouse;

public class GetAllWarehousesQueryHandler
    : IRequestHandler<GetAllWarehousesQuery, IEnumerable<WarehouseResponseDto>>
{
    private readonly IWarehouseRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllWarehousesQueryHandler(
        IWarehouseRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<IEnumerable<WarehouseResponseDto>> Handle(
        GetAllWarehousesQuery request,
        CancellationToken cancellationToken)
    {
        var entities = await _query.GetAllAsync(cancellationToken);

        return entities.Select(entity =>
            _mapper.Map<WarehouseResponseDto>(entity, opt =>
            {
                opt.Items["lang"] = request.Language;
            })
        );
    }
}
