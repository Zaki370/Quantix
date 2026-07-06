using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ShippingClass.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.ShippingClass.Commands.CreateShippingClass;

public class CreateShippingClassCommandHandler
    : IRequestHandler<CreateShippingClassCommand, ShippingClassResponseDto>
{
    private readonly IShippingClassRepositoryCommand _command;
    private readonly IShippingClassRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateShippingClassCommandHandler(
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
        CreateShippingClassCommand request,
        CancellationToken cancellationToken)
    {
        // VALIDATION
        if (await _query.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ConflictException(
                ErrorCode.SHIPPING_CLASS_NAME_ALREADY_EXISTS,
                $"Eine Versandklasse mit dem Namen '{request.Name}' existiert bereits.");

        // CREATE ENTITY
        var entity = _mapper.Map<Domain.Entities.Classification.ShippingClass>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<ShippingClassTranslation>(request);
        entity.Translations.Add(translation);

        // SAVE
        await _command.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<ShippingClassResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
