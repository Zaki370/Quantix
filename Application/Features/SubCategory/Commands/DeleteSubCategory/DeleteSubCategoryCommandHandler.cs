using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.SubCategory.Commands.DeleteSubCategory;

public class DeleteSubCategoryCommandHandler : IRequestHandler<DeleteSubCategoryCommand, bool>
{
    private readonly ISubCategoryRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteSubCategoryCommandHandler(ISubCategoryRepositoryCommand repo, IUnitOfWork uow)
    {
        _repo = repo;   
        _uow = uow;
    }

    public async Task<bool> Handle(DeleteSubCategoryCommand request, CancellationToken cancellationToken)
    {
        var del = await _repo.DeleteByIdAsync(request.Id, cancellationToken);
        if (!del)
            throw new NotFoundException(ErrorCode.SUBCATEGORY_NOT_FOUND);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
