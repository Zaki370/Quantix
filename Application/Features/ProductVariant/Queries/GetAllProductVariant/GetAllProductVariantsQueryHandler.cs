using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariant.Queries.GetAllProductVariant;

public class GetAllProductVariantsQueryHandler
    : IRequestHandler<GetAllProductVariantsQuery, List<ProductVariantResponseDto>>
{
    private readonly IProductVariantRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllProductVariantsQueryHandler(
        IProductVariantRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<ProductVariantResponseDto>> Handle(
        GetAllProductVariantsQuery request,
        CancellationToken cancellationToken)
    {
        var variants = await _query.GetAllAsync(cancellationToken);

        return variants
            .Select(v => _mapper.Map<ProductVariantResponseDto>(v, opt =>
            {
                opt.Items["lang"] = request.Language;
            }))
            .ToList();
    }
}
