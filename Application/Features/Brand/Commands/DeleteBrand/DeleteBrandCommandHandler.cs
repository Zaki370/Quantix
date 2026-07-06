using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.DeleteBrand;

public class DeleteBrandCommandHandler : IRequestHandler<DeleteBrandCommand, bool>
{
    private readonly IBrandRepositoryCommand _command;
    private readonly IBrandRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBrandCommandHandler(
        IBrandRepositoryCommand command,
        IBrandRepositoryQuery query,
        IUnitOfWork unitOfWork)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<bool> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.BRAND_NOT_FOUND,
           $"Marke mit ID '{request.Id}' wurde nicht gefunden.");

        _command.Delete(brand);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}