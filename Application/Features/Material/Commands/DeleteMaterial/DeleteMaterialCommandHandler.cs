using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Commands.DeleteMaterial;

public class DeleteMaterialCommandHandler : IRequestHandler<DeleteMaterialCommand, bool>
{
    private readonly IMaterialRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteMaterialCommandHandler(IMaterialRepositoryCommand repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<bool> Handle(DeleteMaterialCommand request, CancellationToken cancellationToken)
    {
        var del = await _repo.DeleteByIdAsync(request.Id, cancellationToken);
        if (!del)
            throw new NotFoundException(ErrorCode.MATERIAL_NOT_FOUND);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
