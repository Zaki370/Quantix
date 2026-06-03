using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeDefinition.Commands.DeleteProductVariantAttributeDefinition;
using Domain.Enums;
using MediatR;

public class DeleteProductVariantAttributeDefinitionCommandHandler
    : IRequestHandler<DeleteProductVariantAttributeDefinitionCommand, bool>
{
    private readonly IProductVariantAttributeDefinitionRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteProductVariantAttributeDefinitionCommandHandler(
        IProductVariantAttributeDefinitionRepositoryCommand repo,
        IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteProductVariantAttributeDefinitionCommand request,
        CancellationToken cancellationToken)
    {
        var deleted = await _repo.DeleteByIdAsync(request.Id, cancellationToken);

        if (!deleted)
            throw new NotFoundException(ErrorCode.PRODUCTATTRIBUTEDEFINITION_NOT_FOUND);

        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
