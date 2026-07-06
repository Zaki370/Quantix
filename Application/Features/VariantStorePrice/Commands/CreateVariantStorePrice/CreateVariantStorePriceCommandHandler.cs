using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantStorePrice.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantStorePrice.Commands.CreateVariantStorePrice;

public sealed class CreateVariantStorePriceCommandHandler
    : IRequestHandler<CreateVariantStorePriceCommand, VariantStorePriceResponseDto>
{
    private readonly IVariantStorePriceRepositoryCommand _commandRepo;
    private readonly IVariantStorePriceRepositoryQuery _queryRepo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateVariantStorePriceCommandHandler(
        IVariantStorePriceRepositoryCommand commandRepo,
        IVariantStorePriceRepositoryQuery queryRepo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _commandRepo = commandRepo;
        _queryRepo = queryRepo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<VariantStorePriceResponseDto> Handle(
        CreateVariantStorePriceCommand request,
        CancellationToken cancellationToken)
    {
        // Prüfen ob Kombination bereits existiert
        bool exists = await _queryRepo.ExistsAsync(
            request.ProductVariantId,
            request.StoreId,
            cancellationToken);

        if (exists)
            throw new ValidationException(ErrorCode.VARIANTSTOREPRICE_ALREADY_EXISTS);

        var entity = _mapper.Map<Domain.Entities.Stores.VariantStorePrice>(request);

        await _commandRepo.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return _mapper.Map<VariantStorePriceResponseDto>(entity);
    }
}
