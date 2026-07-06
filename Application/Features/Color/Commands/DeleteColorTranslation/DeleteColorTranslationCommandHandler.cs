using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Commands.DeleteColorTranslation;

public class DeleteColorTranslationCommandHandler
    : IRequestHandler<DeleteColorTranslationCommand>
{
    private readonly IColorRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteColorTranslationCommandHandler(
        IColorRepositoryQuery query,
        IUnitOfWork uow)
    {
        _query = query;
        _uow = uow;
    }

    public async Task Handle(
        DeleteColorTranslationCommand request,
        CancellationToken cancellationToken)
    {
        var color = await _query.GetByIdAsync(
            request.ColorId,
            cancellationToken)
            ?? throw new ValidationException(
                ErrorCode.COLOR_NOT_FOUND);

        var translation = color.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
            return;

        if (color.Translations.Count == 1)
            throw new ValidationException(
                ErrorCode.CANNOT_DELETE_LAST_TRANSLATION);

        color.Translations.Remove(translation);

        await _uow.SaveChangesAsync(cancellationToken);
    }
}