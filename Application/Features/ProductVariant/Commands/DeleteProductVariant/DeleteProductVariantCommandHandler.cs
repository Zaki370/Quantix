using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariant.Commands.DeleteProductVariant;

public class DeleteProductVariantCommandHandler
    : IRequestHandler<DeleteProductVariantCommand, bool>
{
    private readonly IProductVariantRepositoryCommand _command;
    private readonly IProductVariantRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteProductVariantCommandHandler(
        IProductVariantRepositoryCommand command,
        IProductVariantRepositoryQuery query,
        IUnitOfWork uow)
    {
        _command = command;
        _query = query;
        _uow = uow;
    }

    public async Task<bool> Handle(
    DeleteProductVariantCommand request,
    CancellationToken cancellationToken)
    {
        var exists = await _query.ExistsByIdAsync(request.Id, cancellationToken);
        if (!exists)
            throw new NotFoundException(ErrorCode.PRODUCTVARIANT_NOT_FOUND);

        await _command.DeleteByIdAsync(request.Id, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
