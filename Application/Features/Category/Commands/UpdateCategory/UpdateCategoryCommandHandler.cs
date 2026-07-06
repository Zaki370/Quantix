using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Category.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.UpdateCategory;

public class UpdateCategoryCommandHandler
    : IRequestHandler<UpdateCategoryCommand, CategoryResponseDto>
{
    private readonly ICategoryRepositoryCommand _repo;
    private readonly ICategoryRepositoryQuery _query;
    private readonly ITranslationService _translationService;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateCategoryCommandHandler(
        ICategoryRepositoryCommand repo,
        ICategoryRepositoryQuery query,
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

    public async Task<CategoryResponseDto> Handle(
    UpdateCategoryCommand request,
    CancellationToken cancellationToken)
    {
        // 1) Category inkl. Translation laden
        var category = await _query.GetByIdWithTranslationAsync(request.Id, request.Language, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.CATEGORY_NOT_FOUND);

        // 2) Prüfen ob Name in dieser Sprache bereits existiert
        if (await _query.ExistsByNameAsync(
            request.Name,
            request.Language,
            cancellationToken,
            request.Id))
        {
            throw new ValidationException(
                ErrorCode.CATEGORY_NAME_ALREADY_EXISTS,
                $"Kategorie mit Namen '{request.Name}' existiert bereits.");
        }

        // 3) Meta-Daten aktualisieren
        category.UpdatedAt = DateTime.UtcNow;

        // 4) Translation holen oder neu anlegen
        var translation = _translationService
            .GetOrCreate(category.Translations, request.Language);

        // 5) Request in Translation mappen
        _mapper.Map(request, translation);

        // 6) Validieren
        var errors = translation.Validate();
        if (errors.Any())
            throw new ValidationException(errors[0], request.Language.ToString());

        // 7) Änderungen speichern
        await _uow.SaveChangesAsync(cancellationToken);

        // 8) DTO zurückgeben
        return _mapper.Map<CategoryResponseDto>(category);
    }
}
