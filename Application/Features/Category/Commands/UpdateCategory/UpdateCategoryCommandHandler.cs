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
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateCategoryCommandHandler(
        ICategoryRepositoryCommand repo,
        ICategoryRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CategoryResponseDto> Handle(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.CATEGORY_NOT_FOUND);

        // Name-Kollision prüfen
        if (await _query.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ConflictException(
                ErrorCode.CATEGORY_NAME_ALREADY_EXISTS,
                $"Kategorie mit Namen '{request.Name}' existiert bereits.");

        // Category aktualisieren
        _mapper.Map(request, category);
        category.UpdatedAt = DateTime.UtcNow;

        // Translation holen oder neu erstellen
        var translation = category.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<CategoryTranslation>(request);
            translation.CategoryId = category.Id;
            category.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        _repo.Update(category);
        await _uow.SaveChangesAsync(cancellationToken);

        // Rückgabe über AutoMapper + Sprache
        return _mapper.Map<CategoryResponseDto>(category, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
