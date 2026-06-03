using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.DeleteBrand;

public class DeleteBrandCommandHandler : IRequestHandler<DeleteBrandCommand, bool>
{
    private readonly IBrandRepositoryCommand _brandCommand;
    private readonly IBrandRepositoryQuery _brandQuery;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBrandCommandHandler(
        IBrandRepositoryCommand brandCommand,
        IBrandRepositoryQuery brandQuery,
        IUnitOfWork unitOfWork)
    {
        _brandCommand = brandCommand;
        _brandQuery = brandQuery;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await _brandQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.BRAND_NOT_FOUND,
           $"Marke mit ID '{request.Id}' wurde nicht gefunden.");

        _brandCommand.Delete(brand);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}