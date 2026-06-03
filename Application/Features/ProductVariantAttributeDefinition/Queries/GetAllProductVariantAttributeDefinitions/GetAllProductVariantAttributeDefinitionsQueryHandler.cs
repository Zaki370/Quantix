using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeDefinition.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariantAttributeDefinition.Queries.GetAllProductVariantAttributeDefinitions;

public class GetAllProductVariantAttributeDefinitionsQueryHandler
    : IRequestHandler<GetAllProductVariantAttributeDefinitionsQuery, List<ProductVariantAttributeDefinitionResponseDto>>
{
    private readonly IProductVariantAttributeDefinitionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllProductVariantAttributeDefinitionsQueryHandler(
        IProductVariantAttributeDefinitionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<ProductVariantAttributeDefinitionResponseDto>> Handle(
        GetAllProductVariantAttributeDefinitionsQuery request,
        CancellationToken cancellationToken)
    {
        var definitions = await _query.GetAllAsync(cancellationToken);

        return definitions
     .Select(def => _mapper.Map<ProductVariantAttributeDefinitionResponseDto>(def))
     .ToList();
    }
}
