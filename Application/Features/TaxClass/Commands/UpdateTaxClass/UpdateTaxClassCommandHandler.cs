using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.TaxClass.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Commands.UpdateTaxClass;

public class UpdateTaxClassCommandHandler
    : IRequestHandler<UpdateTaxClassCommand, TaxClassResponseDto>
{
    private readonly ITaxClassRepositoryCommand _command;
    private readonly ITaxClassRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateTaxClassCommandHandler(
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
        UpdateTaxClassCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.TAX_CLASS_NOT_FOUND,
                $"Steuerklasse mit ID '{request.Id}' wurde nicht gefunden.");

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        // TRANSLATION UPSERT
        var lang = request.Language.ToString();
        var translation = entity.Translations
            .FirstOrDefault(t => t.Language == lang);

        if (translation == null)
        {
            translation = _mapper.Map<TaxClassTranslation>(request);
            translation.TaxClassId = entity.Id;
            entity.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _command.Update(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<TaxClassResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
