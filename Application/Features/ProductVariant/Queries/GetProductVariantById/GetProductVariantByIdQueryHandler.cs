using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariant.Queries.GetProductVariantById;

public class GetProductVariantByIdQueryHandler
    : IRequestHandler<GetProductVariantByIdQuery, ProductVariantResponseDto>
{
    private readonly IProductVariantRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetProductVariantByIdQueryHandler(
        IProductVariantRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<ProductVariantResponseDto> Handle(
        GetProductVariantByIdQuery request,
        CancellationToken cancellationToken)
    {
        var variant = await _query.GetByIdAsync(request.Id, cancellationToken);

        return _mapper.Map<ProductVariantResponseDto>(variant, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
