
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantTierPrice.Commands.DeleteVariantTierPrice;

public sealed class DeleteVariantTierPriceCommandHandler
    : IRequestHandler<DeleteVariantTierPriceCommand, bool>
{
    private readonly IVariantTierPriceRepositoryCommand _command;
    private readonly IVariantTierPriceRepositoryQuery _query;
    private readonly IUnitOfWork _uow;

    public DeleteVariantTierPriceCommandHandler(
        IVariantTierPriceRepositoryCommand command,
        IVariantTierPriceRepositoryQuery query,
        IUnitOfWork uow)
    {
        _command = command;
        _query = query;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteVariantTierPriceCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
            throw new NotFoundException(ErrorCode.VARIANTTIERPRICE_NOT_FOUND);

        _command.Delete(entity);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
