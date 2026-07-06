using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Commands.DeleteMaterialTranslation;

public class DeleteMaterialTranslationCommandHandler
    : IRequestHandler<DeleteMaterialTranslationCommand>
{
    private readonly IMaterialRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteMaterialTranslationCommandHandler(
        IMaterialRepositoryQuery query,
        IUnitOfWork uow)
    {
        _query = query;
        _uow = uow;
    }

    public async Task Handle(
        DeleteMaterialTranslationCommand request,
        CancellationToken cancellationToken)
    {
        var material = await _query.GetByIdAsync(
            request.MaterialId,
            cancellationToken)
            ?? throw new ValidationException(
                ErrorCode.MATERIAL_NOT_FOUND);

        var translation = material.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
            return;

        if (material.Translations.Count == 1)
            throw new ValidationException(
                ErrorCode.CANNOT_DELETE_LAST_TRANSLATION);

        material.Translations.Remove(translation);

        await _uow.SaveChangesAsync(cancellationToken);
    }
}