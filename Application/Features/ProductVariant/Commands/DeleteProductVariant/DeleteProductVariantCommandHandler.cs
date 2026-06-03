using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using MediatR;

namespace Application.Features.ProductVariant.Commands.DeleteProductVariant;

public class DeleteProductVariantCommandHandler
    : IRequestHandler<DeleteProductVariantCommand, bool>
{
    private readonly IProductVariantRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public DeleteProductVariantCommandHandler(
        IProductVariantRepositoryCommand command,
        IUnitOfWork uow)
    {
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteProductVariantCommand request,
        CancellationToken cancellationToken)
    {
        await _command.DeleteByIdAsync(request.Id, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
