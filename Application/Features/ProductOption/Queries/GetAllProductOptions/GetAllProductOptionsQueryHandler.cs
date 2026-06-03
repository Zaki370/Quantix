using Application.Common.Interfaces.Repositories;
using Application.Features.ProductOption.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductOption.Queries.GetAllProductOptions;

public sealed class GetAllProductOptionsQueryHandler
    : IRequestHandler<GetAllProductOptionsQuery, List<ProductOptionResponseDto>>
{
    private readonly IProductOptionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllProductOptionsQueryHandler(
        IProductOptionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<ProductOptionResponseDto>> Handle(
        GetAllProductOptionsQuery request,
        CancellationToken cancellationToken)
    {
        var options = await _query.GetAllAsync(cancellationToken);

        return _mapper.Map<List<ProductOptionResponseDto>>(options, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
