using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.TaxClass.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Commands.CreateTaxClass;

public class CreateTaxClassCommandHandler
    : IRequestHandler<CreateTaxClassCommand, TaxClassResponseDto>
{
    private readonly ITaxClassRepositoryCommand _command;
    private readonly ITaxClassRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateTaxClassCommandHandler(
        ITaxClassRepositoryCommand command,
        ITaxClassRepositoryQuery query,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TaxClassResponseDto> Handle(
        CreateTaxClassCommand request,
        CancellationToken cancellationToken)
    {
        // VALIDATION
        if (await _query.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ConflictException(
                ErrorCode.TAX_CLASS_NAME_ALREADY_EXISTS,
                $"Eine Steuerklasse mit dem Namen '{request.Name}' existiert bereits.");

        // CREATE ENTITY
        var entity = _mapper.Map<Domain.Entities.Classification.TaxClass>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<TaxClassTranslation>(request);
        entity.Translations.Add(translation);

        // SAVE
        await _command.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<TaxClassResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
