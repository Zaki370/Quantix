using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Brand.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.CreateBrand;

public class CreateBrandCommandHandler
    : IRequestHandler<CreateBrandCommand, BrandResponseDto>
{
    private readonly IBrandRepositoryCommand _repo;
    private readonly IBrandRepositoryQuery _query;
    private readonly ISlugService _slugService;
    private readonly ITranslationService _translationService;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateBrandCommandHandler(
        IBrandRepositoryCommand repo,
        IBrandRepositoryQuery query,
        ISlugService slugService,
        ITranslationService translationService,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _slugService = slugService;
        _translationService = translationService;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<BrandResponseDto> Handle(
    CreateBrandCommand request,
    CancellationToken cancellationToken)
    {
        // 1) Prüfen ob Name bereits existiert
        if (await _query.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ValidationException(
                ErrorCode.BRAND_NAME_ALREADY_EXISTS,
                $"Brand mit Namen '{request.Name}' existiert bereits.");

        // 2) Slug generieren (unique)
        var slug = await _slugService.GenerateUniqueSlugAsync(
            request.Name,
            cancellationToken);

        // 3) Brand-Entity erstellen (ohne Translation)
        var brand = new Domain.Entities.Classification.Brand
        {
            Slug = slug,
            Logo = request.Logo,
            IsActive = request.IsActive
        };

        // 4) Translation holen oder neu anlegen
        var translation = _translationService
            .GetOrCreate(brand.Translations, request.Language);

        // 5) Request-Daten in die Translation mappen
        _mapper.Map(request, translation);

        // 6) Translation validieren
        var errors = translation.Validate();
        if (errors.Any())
            throw new ValidationException(errors[0], request.Language.ToString());

        // 7) Brand speichern & Committen
        await _repo.AddAsync(brand, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // 8) DTO zurückgeben
        return _mapper.Map<BrandResponseDto>(brand);
    }
}
