
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantTierPrice.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.VariantTierPrice.Commands.CreateVariantTierPrice;

public sealed class CreateVariantTierPriceCommandHandler
    : IRequestHandler<CreateVariantTierPriceCommand, VariantTierPriceResponseDto>
{
    private readonly IVariantTierPriceRepositoryCommand _command;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateVariantTierPriceCommandHandler(
        IVariantTierPriceRepositoryCommand command,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<VariantTierPriceResponseDto> Handle(
        CreateVariantTierPriceCommand request,
        CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Domain.Entities.Stores.VariantTierPrice>(request);

        await _command.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<VariantTierPriceResponseDto>(entity);
    }
}
