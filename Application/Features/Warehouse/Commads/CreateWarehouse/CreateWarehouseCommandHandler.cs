using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Warehouse.Dtos;
using AutoMapper;
using Domain.Entities.Inventory;
using MediatR;

namespace Application.Features.Warehouse.Commads.CreateWarehouse;

public class CreateWarehouseCommandHandler
    : IRequestHandler<CreateWarehouseCommand, WarehouseResponseDto>
{
    private readonly IWarehouseRepositoryCommand _command;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateWarehouseCommandHandler(
        IWarehouseRepositoryCommand command,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<WarehouseResponseDto> Handle(
        CreateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        // CREATE ENTITY
        var entity = _mapper.Map<Domain.Entities.Inventory.Warehouse>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<WarehouseTranslation>(request);
        entity.Translations.Add(translation);

        // AddressId wird einfach übernommen
        entity.AddressId = request.AddressId;

        // SAVE
        await _command.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<WarehouseResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
