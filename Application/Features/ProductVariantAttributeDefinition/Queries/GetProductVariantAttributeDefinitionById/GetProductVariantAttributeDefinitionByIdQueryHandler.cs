using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeDefinition.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariantAttributeDefinition.Queries.GetProductVariantAttributeDefinitionById;

public class GetProductVariantAttributeDefinitionByIdQueryHandler
    : IRequestHandler<GetProductVariantAttributeDefinitionByIdQuery, ProductVariantAttributeDefinitionResponseDto>
{
    private readonly IProductVariantAttributeDefinitionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetProductVariantAttributeDefinitionByIdQueryHandler(
        IProductVariantAttributeDefinitionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<ProductVariantAttributeDefinitionResponseDto> Handle(
        GetProductVariantAttributeDefinitionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var definition = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (definition == null)
            throw new NotFoundException(ErrorCode.PRODUCTATTRIBUTEDEFINITION_NOT_FOUND);

        return _mapper.Map<ProductVariantAttributeDefinitionResponseDto>(definition);
    }
}