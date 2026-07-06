using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.DeleteBrandTranslation;

public class DeleteBrandTranslationCommandHandler
    : IRequestHandler<DeleteBrandTranslationCommand>
{
    private readonly IBrandRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteBrandTranslationCommandHandler(
        IBrandRepositoryQuery query,
        IUnitOfWork uow)
    {
        _query = query;
        _uow = uow;
    }

    public async Task Handle(
        DeleteBrandTranslationCommand request,
        CancellationToken cancellationToken)
    {
        // 1) Brand inkl. der gewünschten Translation laden
        var brand = await _query.GetByIdWithTranslationAsync(request.BrandId, request.Language, cancellationToken)
            ?? throw new ValidationException(ErrorCode.BRAND_NOT_FOUND);

        // 2) Translation für die gewünschte Sprache suchen
        var translation = brand.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        // 3) Wenn keine Translation existiert → nichts zu tun
        if (translation == null)
            return;

        // 4) Sicherstellen, dass nicht die letzte Translation gelöscht wird
        if (brand.Translations.Count == 1)
            throw new ValidationException(ErrorCode.CANNOT_DELETE_LAST_TRANSLATION);

        // 5) Translation entfernen
        brand.Translations.Remove(translation);

        // 6) Änderungen speichern
        await _uow.SaveChangesAsync(cancellationToken);
    }
}