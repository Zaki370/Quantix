using Application.Common.Interfaces.Repositories;
using Application.Features.Product.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Product.Queries.GettAllProduct;

public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, ProductResponseDto>
{
    private readonly IProductRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetProductByIdQueryHandler(
        IProductRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<ProductResponseDto> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _query.GetByIdAsync(request.Id, cancellationToken);

        return _mapper.Map<ProductResponseDto>(product, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
