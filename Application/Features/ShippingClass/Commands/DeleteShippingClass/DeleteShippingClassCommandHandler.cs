using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.ShippingClass.Commands.DeleteShippingClass;

public class DeleteShippingClassCommandHandler : IRequestHandler<DeleteShippingClassCommand, bool>
{
    private readonly IShippingClassRepositoryCommand _command;
    private readonly IShippingClassRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteShippingClassCommandHandler(
        IShippingClassRepositoryCommand command,
        IShippingClassRepositoryQuery query,
        IUnitOfWork unitOfWork)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteShippingClassCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.SHIPPING_CLASS_NOT_FOUND, $"Versandklasse mit ID '{request.Id}' wurde nicht gefunden.");

        _command.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}