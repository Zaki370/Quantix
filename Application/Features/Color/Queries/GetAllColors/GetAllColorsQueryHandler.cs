using Application.Common.Interfaces.Repositories;
using Application.Features.Color.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Color.Queries.GetAllColors;

public class GetAllColorsQueryHandler
    : IRequestHandler<GetAllColorsQuery, List<ColorResponseDto>>
{
    private readonly IColorRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllColorsQueryHandler(
        IColorRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<ColorResponseDto>> Handle(
        GetAllColorsQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _query.GetAllAsync(cancellationToken);

        return list
            .Select(color =>
                _mapper.Map<ColorResponseDto>(color, opt =>
                {
                    opt.Items["lang"] = request.Language;
                })
            )
            .ToList();
    }
}
