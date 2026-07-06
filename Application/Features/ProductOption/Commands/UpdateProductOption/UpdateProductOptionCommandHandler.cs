
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductOption.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Catalog;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductOption.Commands.UpdateProductOption;

public sealed class UpdateProductOptionCommandHandler
    : IRequestHandler<UpdateProductOptionCommand, ProductOptionResponseDto>
{
    private readonly IProductOptionRepositoryCommand _command;
    private readonly IProductOptionRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateProductOptionCommandHandler(
        IProductOptionRepositoryCommand command,
        IProductOptionRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductOptionResponseDto> Handle(UpdateProductOptionCommand request, CancellationToken cancellationToken)
    {
        //
        // 1. Laden
        //
        var option = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (option is null)
            throw new NotFoundException(ErrorCode.PRODUCTOPTION_NOT_FOUND);

        //
        // 2. Grunddaten mappen (Name kommt später über Translation)
        //
        _mapper.Map(request, option);

        //
        // 3. ProductOption Translation aktualisieren oder anlegen
        //
        var translation = option.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation is null)
        {
            translation = new ProductOptionTranslation
            {
                Language = request.Language,
                Name = request.Name
            };

            option.Translations.Add(translation);
        }
        else
        {
            translation.Name = request.Name;
        }

        //
        // 4. Values aktualisieren
        //
        foreach (var valueDto in request.Values)
        {
            var value = option.Values.FirstOrDefault(v => v.Id == valueDto.Id);

            if (value is null)
            {
                // Neues Value
                value = new ProductOptionValue
                {
                    SortOrder = valueDto.SortOrder
                };

                value.Translations.Add(new ProductOptionValueTranslation
                {
                    Language = request.Language,
                    Value = valueDto.Value
                });

                option.Values.Add(value);
            }
            else
            {
                // Existierendes Value aktualisieren
                value.SortOrder = valueDto.SortOrder;

                var valueTranslation = value.Translations
                    .FirstOrDefault(t => t.Language == request.Language);

                if (valueTranslation is null)
                {
                    value.Translations.Add(new ProductOptionValueTranslation
                    {
                        Language = request.Language,
                        Value = valueDto.Value
                    });
                }
                else
                {
                    valueTranslation.Value = valueDto.Value;
                }
            }
        }

        //
        // 5. Speichern
        //
        _command.Update(option, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        //
        // 6. Neu laden (damit Values + Translations vollständig sind)
        //
        var updated = await _query.GetByIdAsync(option.Id, cancellationToken);

        //
        // 7. ResponseDto mappen (mit Fallback)
        //
        return _mapper.Map<ProductOptionResponseDto>(updated, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
