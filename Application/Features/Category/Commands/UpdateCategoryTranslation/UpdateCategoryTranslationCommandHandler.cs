using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Category.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.UpdateCategoryTranslation;

public class UpdateCategoryTranslationCommandHandler
    : IRequestHandler<UpdateCategoryTranslationCommand, CategoryResponseDto>
{
    private readonly ICategoryRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateCategoryTranslationCommandHandler(
        ICategoryRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CategoryResponseDto> Handle(
        UpdateCategoryTranslationCommand request,
        CancellationToken cancellationToken)
    {
        // 1) Category inkl. Translation laden
        var category = await _query.GetByIdWithTranslationAsync(
            request.CategoryId,
            request.Language,
            cancellationToken)
            ?? throw new ValidationException(
                ErrorCode.CATEGORY_NOT_FOUND);

        // 2) Translation suchen
        var translation = category.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        // 3) Falls nicht vorhanden → neue Translation anlegen
        if (translation == null)
        {
            translation = new CategoryTranslation
            {
                CategoryId = category.Id,
                Language = request.Language
            };

            category.Translations.Add(translation);
        }

        // 4) Request in Translation mappen
        _mapper.Map(request, translation);

        // 5) Änderungen speichern
        await _uow.SaveChangesAsync(cancellationToken);

        // 6) DTO zurückgeben
        return _mapper.Map<CategoryResponseDto>(category);
    }
}