using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantStorePrice.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantStorePrice.Commands.UpdateVariantStorePrice;

public sealed class UpdateVariantStorePriceCommandHandler
    : IRequestHandler<UpdateVariantStorePriceCommand, VariantStorePriceResponseDto>
{
    private readonly IVariantStorePriceRepositoryCommand _commandRepo;
    private readonly IVariantStorePriceRepositoryQuery _queryRepo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateVariantStorePriceCommandHandler(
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
        UpdateVariantStorePriceCommand request,
        CancellationToken cancellationToken)
    {
        // 1) Entity holen
        var entity = await _queryRepo.GetByIdAsync(request.Id, cancellationToken);

        if (entity == null)
            throw new NotFoundException(ErrorCode.VARIANTSTOREPRICE_NOT_FOUND);

        // 2) Prüfen ob neue Kombination (Variant + Store) doppelt wäre
        bool exists = await _queryRepo.ExistsOtherAsync(
            request.Id,
            request.ProductVariantId,
            request.StoreId,
            cancellationToken);

        if (exists)
            throw new ValidationException(ErrorCode.VARIANTSTOREPRICE_ALREADY_EXISTS);

        // 3) Mapping auf bestehende Entity
        _mapper.Map(request, entity);

        // 4) Update speichern
        _commandRepo.Update(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // 5) Response zurückgeben
        return _mapper.Map<VariantStorePriceResponseDto>(entity);
    }
}
