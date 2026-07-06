using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Warehouse.Dtos;
using AutoMapper;
using Domain.Entities.Inventory;
using Domain.Enums;
using MediatR;
using System.Net;

namespace Application.Features.Warehouse.Commads.UpdateWarehouse;

public class UpdateWarehouseCommandHandler
    : IRequestHandler<UpdateWarehouseCommand, WarehouseResponseDto>
{
    private readonly IWarehouseRepositoryCommand _command;
    private readonly IWarehouseRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateWarehouseCommandHandler(
        IWarehouseRepositoryCommand command,
        IWarehouseRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<WarehouseResponseDto> Handle(
        UpdateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.WAREHOUSE_NOT_FOUND);

        // BASE UPDATE
        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        // ADDRESS UPDATE
        entity.AddressId = request.AddressId;

        // TRANSLATION UPSERT
        var translation = entity.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<WarehouseTranslation>(request);
            translation.WarehouseId = entity.Id;
            entity.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _command.Update(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<WarehouseResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
