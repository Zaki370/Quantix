using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Category.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.CreateCategory;

public class CreateCategoryCommandHandler
    : IRequestHandler<CreateCategoryCommand, CategoryResponseDto>
{
    private readonly ICategoryRepositoryCommand _repo;
    private readonly ICategoryRepositoryQuery _query;
    private readonly ISlugService _slugService;
    private readonly ITranslationService _translationService;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateCategoryCommandHandler(
        ICategoryRepositoryCommand repo,
        ICategoryRepositoryQuery query,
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

    public async Task<CategoryResponseDto> Handle(
    CreateCategoryCommand request,
    CancellationToken cancellationToken)
    {
        // 1) Prüfen ob Name existiert
        if (await _query.ExistsByNameAsync(
            request.Name,
            request.Language,
            cancellationToken))
        {
            throw new ValidationException(
                ErrorCode.CATEGORY_NAME_ALREADY_EXISTS,
                $"Kategorie mit Namen '{request.Name}' existiert bereits.");
        }

        // 2) Slug generieren
        var slug = await _slugService.GenerateUniqueSlugAsync(
            request.Name,
            cancellationToken);

        // 3) Category erstellen
        var category = new Domain.Entities.Classification.Category
        {
            Slug = slug
        };

        // 4) Translation holen oder erstellen
        var translation = _translationService
            .GetOrCreate(category.Translations, request.Language);

        // 5) Request in Translation mappen
        _mapper.Map(request, translation);

        // 6) Validieren
        var errors = translation.Validate();
        if (errors.Any())
            throw new ValidationException(errors[0], request.Language.ToString());

        // 7) Category speichern & committen
        await _repo.AddAsync(category, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // 8) DTO zurückgeben
        return _mapper.Map<CategoryResponseDto>(category);
    }
}
