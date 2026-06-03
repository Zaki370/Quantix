using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantTierPrice.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantTierPrice.Queries.GetVariantTierPriceById;

public sealed class GetVariantTierPriceByIdQueryHandler
    : IRequestHandler<GetVariantTierPriceByIdQuery, VariantTierPriceResponseDto>
{
    private readonly IVariantTierPriceRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetVariantTierPriceByIdQueryHandler(
        IVariantTierPriceRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<VariantTierPriceResponseDto> Handle(
        GetVariantTierPriceByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
            throw new NotFoundException(ErrorCode.VARIANTTIERPRICE_NOT_FOUND);

        return _mapper.Map<VariantTierPriceResponseDto>(entity);
    }
}
