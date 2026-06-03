using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantStorePrice.Commands.DeleteVariantStorePrice;

public sealed class DeleteVariantStorePriceCommandHandler
    : IRequestHandler<DeleteVariantStorePriceCommand, bool>
{
    private readonly IVariantStorePriceRepositoryCommand _commandRepo;
    private readonly IVariantStorePriceRepositoryQuery _queryRepo;
    private readonly IUnitOfWork _uow;

    public DeleteVariantStorePriceCommandHandler(
        IVariantStorePriceRepositoryCommand commandRepo,
        IVariantStorePriceRepositoryQuery queryRepo,
        IUnitOfWork uow)
    {
        _commandRepo = commandRepo;
        _queryRepo = queryRepo;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteVariantStorePriceCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await _queryRepo.GetByIdAsync(request.Id, cancellationToken);

        if (entity == null)
            throw new NotFoundException(ErrorCode.VARIANTSTOREPRICE_NOT_FOUND);

        _commandRepo.Delete(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
