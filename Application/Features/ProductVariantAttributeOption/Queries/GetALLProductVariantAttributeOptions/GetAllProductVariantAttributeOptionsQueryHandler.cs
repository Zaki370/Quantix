using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeOption.Dtos;
using Application.Features.ProductVariantAttributeOption.Queries.GetALLProductVariantAttributeOptions;
using AutoMapper;
using MediatR;

public class GetAllProductVariantAttributeOptionsQueryHandler
    : IRequestHandler<GetAllProductVariantAttributesOptionsQuery, List<ProductVariantAttributeOptionResponseDto>>
{
    private readonly IProductVariantAttributeOptionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllProductVariantAttributeOptionsQueryHandler(
        IProductVariantAttributeOptionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<ProductVariantAttributeOptionResponseDto>> Handle(
        GetAllProductVariantAttributesOptionsQuery request,
        CancellationToken cancellationToken)
    {
        var items = await _query.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ProductVariantAttributeOptionResponseDto>>(items);
    }
}
