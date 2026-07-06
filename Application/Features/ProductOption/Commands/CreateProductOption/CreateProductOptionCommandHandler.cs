using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductOption.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Catalog;
using MediatR;

namespace Application.Features.ProductOption.Commands.CreateProductOption;

public sealed class CreateProductOptionCommandHandler
    : IRequestHandler<CreateProductOptionCommand, ProductOptionResponseDto>
{
    private readonly IProductOptionRepositoryCommand _command;
    private readonly IProductOptionRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateProductOptionCommandHandler(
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

    public async Task<ProductOptionResponseDto> Handle(CreateProductOptionCommand request, CancellationToken cancellationToken)
    {
        //
        // 1. ProductOption Grundentity aus Command mappen
        //
        var option = _mapper.Map<Domain.Entities.Catalog.ProductOption>(request);

        //
        // 2. Translation für ProductOption erzeugen
        //
        option.Translations.Add(new ProductOptionTranslation
        {
            Language = request.Language,
            Name = request.Name
        });

        //
        // 3. Values + deren Translations erzeugen
        //
        foreach (var v in request.Values)
        {
            var value = new ProductOptionValue
            {
                SortOrder = v.SortOrder
            };

            value.Translations.Add(new ProductOptionValueTranslation
            {
                Language = request.Language,
                Value = v.Value
            });

            option.Values.Add(value);
        }

        //
        // 4. Speichern
        //
        await _command.AddAsync(option, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        //
        // 5. Neu laden (damit Values + Translations vollständig sind)
        //
        var created = await _query.GetByIdAsync(option.Id, cancellationToken);

        //
        // 6. ResponseDto mappen (mit Fallback)
        //
        return _mapper.Map<ProductOptionResponseDto>(created, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
