using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductOption.Commands.DeleteProductOption;

public sealed class DeleteProductOptionCommandHandler
    : IRequestHandler<DeleteProductOptionCommand, bool>
{
    private readonly IProductOptionRepositoryCommand _command;
    private readonly IProductOptionRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductOptionCommandHandler(
        IProductOptionRepositoryCommand command,
        IProductOptionRepositoryQuery query,
        IUnitOfWork unitOfWork)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteProductOptionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
            throw new NotFoundException(ErrorCode.PRODUCTOPTION_NOT_FOUND);

        _command.Delete(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
