using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariantAttributeOption.Commands.DeleteProductVariantAttributeOption;

public class DeleteProductVariantAttributeOptionCommandHandler
    : IRequestHandler<DeleteProductVariantAttributeOptionCommand, bool>
{
    private readonly IProductVariantAttributeOptionRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public DeleteProductVariantAttributeOptionCommandHandler(
        IProductVariantAttributeOptionRepositoryCommand command,
        IUnitOfWork uow)
    {
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteProductVariantAttributeOptionCommand request,
        CancellationToken cancellationToken)
    {
        var deleted = await _command.DeleteByIdAsync(request.Id, cancellationToken);

        if (!deleted)
            throw new NotFoundException(ErrorCode.PRODUCTATTRIBUTEOPTION_NOT_FOUND);

        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
