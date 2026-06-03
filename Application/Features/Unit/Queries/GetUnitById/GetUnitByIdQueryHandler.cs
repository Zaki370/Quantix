using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Unit.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Unit.Queries.GetUnitById;

public class GetUnitByIdQueryHandler
    : IRequestHandler<GetUnitByIdQuery, UnitResponseDto>
{
    private readonly IUnitRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetUnitByIdQueryHandler(
        IUnitRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<UnitResponseDto> Handle(
        GetUnitByIdQuery request,
        CancellationToken cancellationToken)
    {
        var unit = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UNIT_NOT_FOUND);

        return _mapper.Map<UnitResponseDto>(unit, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
