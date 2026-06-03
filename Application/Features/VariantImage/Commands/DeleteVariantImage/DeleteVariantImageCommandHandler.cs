using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantImage.Commands.DeleteVariantImage;

public sealed class DeleteVariantImageCommandHandler
    : IRequestHandler<DeleteVariantImageCommand, bool>
{
    private readonly IVariantImageRepositoryQuery _query;
    private readonly IVariantImageRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public DeleteVariantImageCommandHandler(
        IVariantImageRepositoryQuery query,
        IVariantImageRepositoryCommand command,
        IUnitOfWork uow)
    {
        _query = query;
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(DeleteVariantImageCommand request, CancellationToken cancellationToken)
    {
        var image = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (image is null)
            throw new NotFoundException(ErrorCode.VARIANTIMAGE_NOT_FOUND);

        _command.Delete(image);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
