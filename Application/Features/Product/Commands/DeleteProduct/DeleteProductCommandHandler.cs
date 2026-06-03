using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Product.Commands.DeleteProduct;

public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public DeleteProductCommandHandler(IProductRepositoryCommand command, IUnitOfWork uow)
    {
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        await _command.DeleteByIdAsync(request.Id, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
