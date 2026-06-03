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
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateBrandCommandHandler(
        IBrandRepositoryCommand repo,
        IBrandRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<BrandResponseDto> Handle(
        UpdateBrandCommand request,
        CancellationToken cancellationToken)
    {
        var brand = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.BRAND_NOT_FOUND,
                $"Brand mit ID '{request.Id}' wurde nicht gefunden.");

        // Name-Kollision prüfen
        if (await _query.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ConflictException(
                ErrorCode.BRAND_NAME_ALREADY_EXISTS,
                $"Brand mit Namen '{request.Name}' existiert bereits.");

        // Brand aktualisieren
        _mapper.Map(request, brand);
        brand.UpdatedAt = DateTime.UtcNow;

        // Translation holen oder neu erstellen
        var translation = brand.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<BrandTranslation>(request);
            translation.BrandId = brand.Id;
            brand.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        _repo.Update(brand, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BrandResponseDto>(brand, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
