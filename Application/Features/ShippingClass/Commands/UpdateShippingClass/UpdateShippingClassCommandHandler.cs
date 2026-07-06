using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ShippingClass.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.ShippingClass.Commands.UpdateShippingClass;

public class UpdateShippingClassCommandHandler
    : IRequestHandler<UpdateShippingClassCommand, ShippingClassResponseDto>
{
    private readonly IShippingClassRepositoryCommand _command;
    private readonly IShippingClassRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateShippingClassCommandHandler(
        IShippingClassRepositoryCommand command,
        IShippingClassRepositoryQuery query,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ShippingClassResponseDto> Handle(
        UpdateShippingClassCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.SHIPPING_CLASS_NOT_FOUND,
                $"Versandklasse mit ID '{request.Id}' wurde nicht gefunden.");

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        // TRANSLATION UPSERT
        var translation = entity.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<ShippingClassTranslation>(request);
            translation.ShippingClassId = entity.Id;
            entity.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _command.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<ShippingClassResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
