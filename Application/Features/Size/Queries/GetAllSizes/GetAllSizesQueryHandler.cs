using Application.Common.Interfaces.Repositories;
using Application.Features.Size.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Size.Queries.GetAllSizes;

public class GetAllSizesQueryHandler
    : IRequestHandler<GetAllSizesQuery, List<SizeResponseDto>>
{
    private readonly ISizeRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllSizesQueryHandler(
        ISizeRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<SizeResponseDto>> Handle(
        GetAllSizesQuery request,
        CancellationToken cancellationToken)
    {
        var sizes = await _query.GetAllAsync(cancellationToken);

        return sizes
            .Select(size =>
                _mapper.Map<SizeResponseDto>(size, opt =>
                {
                    opt.Items["lang"] = request.Language;
                })
            )
            .ToList();
    }
}
