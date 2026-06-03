using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Commands.DeleteTaxClass;

public class DeleteTaxClassCommandHandler : IRequestHandler<DeleteTaxClassCommand, bool>
{
    private readonly ITaxClassRepositoryCommand _command;
    private readonly ITaxClassRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaxClassCommandHandler(
        ITaxClassRepositoryCommand command,
        ITaxClassRepositoryQuery query,
        IUnitOfWork unitOfWork)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteTaxClassCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TAX_CLASS_NOT_FOUND, $"Steuerklasse mit ID '{request.Id}' wurde nicht gefunden.");

        _command.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}