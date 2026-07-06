using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.DeleteCollectionTranslation;

public class DeleteCollectionTranslationCommandHandler
    : IRequestHandler<DeleteCollectionTranslationCommand>
{
    private readonly ICollectionRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteCollectionTranslationCommandHandler(
        ICollectionRepositoryQuery query,
        IUnitOfWork uow)
    {
        _query = query;
        _uow = uow;
    }

    public async Task Handle(
        DeleteCollectionTranslationCommand request,
        CancellationToken cancellationToken)
    {
        // Collection inkl. gewünschter Translation laden
        var collection = await _query.GetByIdWithTranslationAsync(
            request.CollectionId,
            request.Language,
            cancellationToken)
            ?? throw new ValidationException(
                ErrorCode.COLLECTION_NOT_FOUND);

        // Translation für die gewünschte Sprache holen
        var translation = collection.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        // Wenn keine Translation existiert → nichts zu tun
        if (translation == null)
            return;

        // Letzte Translation darf nicht gelöscht werden
        if (collection.Translations.Count == 1)
            throw new ValidationException(
                ErrorCode.CANNOT_DELETE_LAST_TRANSLATION);

        // Translation entfernen & cimmitten
        collection.Translations.Remove(translation);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}