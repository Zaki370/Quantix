using Application.Common.Interfaces.Repositories;
using Application.Features.Unit.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Unit.Queries.GetAllUnits;

public class GetAllUnitsQueryHandler
    : IRequestHandler<GetAllUnitsQuery, List<UnitResponseDto>>
{
    private readonly IUnitRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllUnitsQueryHandler(
        IUnitRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<UnitResponseDto>> Handle(
        GetAllUnitsQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _query.GetAllAsync(cancellationToken);

        return list
            .Select(unit =>
                _mapper.Map<UnitResponseDto>(unit, opt =>
                {
                    opt.Items["lang"] = request.Language;
                })
            )
            .ToList();
    }
}
