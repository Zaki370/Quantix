using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Category.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.CreateCategory;

public class CreateCategoryCommandHandler
    : IRequestHandler<CreateCategoryCommand, CategoryResponseDto>
{
    private readonly ICategoryRepositoryCommand _repo;
    private readonly ICategoryRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateCategoryCommandHandler(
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
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        // Name prüfen
        if (await _query.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ConflictException(
                ErrorCode.CATEGORY_NAME_ALREADY_EXISTS,
                $"Kategorie mit Namen '{request.Name}' existiert bereits.");

        // Category mappen
        var category = _mapper.Map<Domain.Entities.Category>(request);

        // Translation erzeugen
        var translation = _mapper.Map<CategoryTranslation>(request);
        translation.Category = category;
        category.Translations.Add(translation);

        // Speichern
        await _repo.AddAsync(category, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // Rückgabe mit Sprache
        return _mapper.Map<CategoryResponseDto>(category, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
