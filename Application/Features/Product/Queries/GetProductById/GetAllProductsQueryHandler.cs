using Application.Common.Interfaces.Repositories;
using Application.Features.Product.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Product.Queries.GetProductById;

public class GetAllProductsQueryHandler
    : IRequestHandler<GetAllProductsQuery, List<ProductResponseDto>>
{
    private readonly IProductRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllProductsQueryHandler(
        IProductRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<ProductResponseDto>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _query.GetAllAsync(cancellationToken);

        return products
            .Select(p => _mapper.Map<ProductResponseDto>(p, opt =>
            {
                opt.Items["lang"] = request.Language;
            }))
            .ToList();
    }
}
