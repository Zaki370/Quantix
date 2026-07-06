using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Product.Commands.DeleteProduct;

public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepositoryCommand _command;
    private readonly IProductRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteProductCommandHandler(
        IProductRepositoryCommand command,
        IProductRepositoryQuery query,
        IUnitOfWork uow)
    {
        _command = command;
        _query = query;
        _uow = uow;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var exists = await _query.ExistsByIdAsync(request.Id, cancellationToken);
        if (!exists)
            throw new NotFoundException(ErrorCode.PRODUCT_NOT_FOUND);

        await _command.DeleteByIdAsync(request.Id, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
