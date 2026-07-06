using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Brand.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.UpdateBrand;

public class UpdateBrandCommandHandler
    : IRequestHandler<UpdateBrandCommand, BrandResponseDto>
{
    private readonly IBrandRepositoryCommand _repo;
    private readonly IBrandRepositoryQuery _query;
    private readonly ITranslationService _translationService;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateBrandCommandHandler(
        IBrandRepositoryCommand repo,
        IBrandRepositoryQuery query,
        ITranslationService translationService,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _translationService = translationService;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<BrandResponseDto> Handle(
    UpdateBrandCommand request,
    CancellationToken cancellationToken)
    {
        // 1) Brand inkl. Translation für die gewünschte Sprache laden
        var brand = await _query.GetByIdWithTranslationAsync(
            request.Id, 
            request.Language, 
            cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.BRAND_NOT_FOUND,
                $"Brand mit ID '{request.Id}' wurde nicht gefunden.");

        // 2) Prüfen, ob der Name in dieser Sprache bereits existiert
        if (await _query.ExistsByNameAsync(
            request.Name,
            request.Language,
            cancellationToken,
            request.Id))
        {
            throw new ValidationException(
                ErrorCode.BRAND_NAME_ALREADY_EXISTS,
                $"Brand mit Namen '{request.Name}' existiert bereits.");
        }

        // 3) Meta-Daten aktualisieren
        brand.Logo = request.Logo;
        brand.IsActive = request.IsActive;
        brand.UpdatedAt = DateTime.UtcNow;

        // 4) Translation holen oder neu anlegen
        var translation = _translationService
            .GetOrCreate(brand.Translations, request.Language);

        // 5) Request-Daten in die Translation mappen
        _mapper.Map(request, translation);

        // 6) Translation validieren
        var errors = translation.Validate();
        if (errors.Any())
            throw new ValidationException(errors[0], request.Language.ToString());

        // 7) Änderungen speichern
        await _uow.SaveChangesAsync(cancellationToken);

        // 8) DTO zurückgeben
        return _mapper.Map<BrandResponseDto>(brand);
    }
}
