using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.DeleteCategory;

public class DeleteCategoryCommandHandler
    : IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly ICategoryRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryCommandHandler(
        ICategoryRepositoryCommand repo,
        IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var del = await _repo.DeleteByIdAsync(request.Id, cancellationToken);
        if (!del)
            throw new NotFoundException(ErrorCode.CATEGORY_NOT_FOUND);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
