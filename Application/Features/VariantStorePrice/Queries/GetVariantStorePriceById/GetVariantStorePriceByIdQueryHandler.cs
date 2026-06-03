using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantStorePrice.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantStorePrice.Queries.GetVariantStorePriceById;

public sealed class GetVariantStorePriceByIdQueryHandler
    : IRequestHandler<GetVariantStorePriceByIdQuery, VariantStorePriceResponseDto>
{
    private readonly IVariantStorePriceRepositoryQuery _queryRepo;
    private readonly IMapper _mapper;

    public GetVariantStorePriceByIdQueryHandler(
        IVariantStorePriceRepositoryQuery queryRepo,
        IMapper mapper)
    {
        _queryRepo = queryRepo;
        _mapper = mapper;
    }

    public async Task<VariantStorePriceResponseDto> Handle(
        GetVariantStorePriceByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _queryRepo.GetByIdAsync(request.Id, cancellationToken);

        if (entity == null)
            throw new NotFoundException(ErrorCode.VARIANTSTOREPRICE_NOT_FOUND);

        return _mapper.Map<VariantStorePriceResponseDto>(entity);
    }
}
