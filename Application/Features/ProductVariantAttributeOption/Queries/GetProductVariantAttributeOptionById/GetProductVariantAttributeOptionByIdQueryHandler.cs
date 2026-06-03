using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeOption.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariantAttributeOption.Queries.GetProductVariantAttributeOptionById;

public class GetProductVariantAttributeOptionByIdQueryHandler
    : IRequestHandler<GetProductVariantAttributeOptionByIdQuery, ProductVariantAttributeOptionResponseDto>
{
    private readonly IProductVariantAttributeOptionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetProductVariantAttributeOptionByIdQueryHandler(
        IProductVariantAttributeOptionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<ProductVariantAttributeOptionResponseDto> Handle(
        GetProductVariantAttributeOptionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (entity == null)
            throw new NotFoundException(ErrorCode.PRODUCTATTRIBUTEOPTION_NOT_FOUND);

        return _mapper.Map<ProductVariantAttributeOptionResponseDto>(entity);
    }
}
