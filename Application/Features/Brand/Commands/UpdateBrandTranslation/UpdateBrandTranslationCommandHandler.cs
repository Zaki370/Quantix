using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Brand.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.UpdateBrandTranslation;

public class UpdateBrandTranslationCommandHandler
    : IRequestHandler<UpdateBrandTranslationCommand, BrandResponseDto>
{
    private readonly IBrandRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateBrandTranslationCommandHandler(
        IBrandRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<BrandResponseDto> Handle(
    UpdateBrandTranslationCommand request,
    CancellationToken cancellationToken)
    {
        // 1) Brand inkl. Translation laden
        var brand = await _query.GetByIdWithTranslationAsync(
            request.BrandId,
            request.Language,
            cancellationToken)
            ?? throw new ValidationException(ErrorCode.BRAND_NOT_FOUND);

        // 2) Translation holen oder erstellen
        var translation = brand.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = new BrandTranslation
            {
                BrandId = brand.Id,
                Language = request.Language
            };

            brand.Translations.Add(translation);
        }

        // 3) Prüfen ob Name sich wirklich ändert (verhindert unnötige DB-Calls)
        if (translation.Name != request.Name)
        {
            if (await _query.ExistsByNameAsync(
                request.Name,
                request.Language,
                cancellationToken,
                request.BrandId))
            {
                throw new ValidationException(
                    ErrorCode.BRAND_NAME_ALREADY_EXISTS,
                    $"Brand mit Namen '{request.Name}' existiert bereits.");
            }
        }

        // 4) Mapping
        _mapper.Map(request, translation);

        // 5) Validation
        var errors = translation.Validate();
        if (errors.Any())
            throw new ValidationException(errors);

        // 6) Save
        await _uow.SaveChangesAsync(cancellationToken);

        // 7) Response
        return _mapper.Map<BrandResponseDto>(brand);
    }
}