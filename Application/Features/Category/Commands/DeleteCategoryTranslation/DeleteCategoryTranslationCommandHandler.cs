using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.DeleteCategoryTranslation;

public class DeleteCategoryTranslationCommandHandler
    : IRequestHandler<DeleteCategoryTranslationCommand>
{
    private readonly ICategoryRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryTranslationCommandHandler(
        ICategoryRepositoryQuery query,
        IUnitOfWork uow)
    {
        _query = query;
        _uow = uow;
    }

    public async Task Handle(
        DeleteCategoryTranslationCommand request,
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

        // 3) Wenn keine Translation existiert → nichts tun
        if (translation == null)
            return;

        // 4) Letzte Translation darf nicht gelöscht werden
        if (category.Translations.Count == 1)
            throw new ValidationException(
                ErrorCode.CANNOT_DELETE_LAST_TRANSLATION);

        // 5) Translation entfernen
        category.Translations.Remove(translation);

        // 6) Änderungen speichern
        await _uow.SaveChangesAsync(cancellationToken);
    }
}