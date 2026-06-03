namespace Application.Features.VariantTierPrice.Commands.UpdateVariantTierPrice;

using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantTierPrice.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

public sealed class UpdateVariantTierPriceCommandHandler
    : IRequestHandler<UpdateVariantTierPriceCommand, VariantTierPriceResponseDto>
{
    private readonly IVariantTierPriceRepositoryCommand _command;
    private readonly IVariantTierPriceRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateVariantTierPriceCommandHandler(
        IVariantTierPriceRepositoryCommand command,
        IVariantTierPriceRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<VariantTierPriceResponseDto> Handle(
        UpdateVariantTierPriceCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
            throw new NotFoundException(ErrorCode.VARIANTTIERPRICE_NOT_FOUND);

        _mapper.Map(request, entity);

        _command.Update(entity);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<VariantTierPriceResponseDto>(entity);
    }
}
