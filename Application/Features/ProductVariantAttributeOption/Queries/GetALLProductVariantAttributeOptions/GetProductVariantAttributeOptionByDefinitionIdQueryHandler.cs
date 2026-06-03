using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeOption.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariantAttributeOption.Queries.GetALLProductVariantAttributeOptions;

public class GetProductVariantAttributeOptionByDefinitionIdQueryHandler
    : IRequestHandler<GetProductVariantAttributeOptionByDefinitionIdQuery, List<ProductVariantAttributeOptionResponseDto>>
{
    private readonly IProductVariantAttributeOptionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetProductVariantAttributeOptionByDefinitionIdQueryHandler(
        IProductVariantAttributeOptionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<ProductVariantAttributeOptionResponseDto>> Handle(
        GetProductVariantAttributeOptionByDefinitionIdQuery request,
        CancellationToken cancellationToken)
    {
        var items = await _query.FindAsync(
            x => x.AttributeDefinitionId == request.AttributeDefinitionId,
            cancellationToken
        );

        return _mapper.Map<List<ProductVariantAttributeOptionResponseDto>>(items);
    }
}
