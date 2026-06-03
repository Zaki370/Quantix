using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.PhoneNumber.Commands.UpdatePhoneNumber;

public class UpdatePhoneNumberCommandHandler
    : IRequestHandler<UpdatePhoneNumberCommand, bool>
{
    private readonly IPhoneNumberRepositoryQuery _query;
    private readonly IPhoneNumberRepositoryCommand _command;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePhoneNumberCommandHandler(
        IPhoneNumberRepositoryQuery query,
        IPhoneNumberRepositoryCommand command,
        IUnitOfWork unitOfWork)
    {
        _query = query;
        _command = command;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        UpdatePhoneNumberCommand request,
        CancellationToken cancellationToken)
    {
        var phone = await _query.GetByIdAsync(
            request.PhoneNumberId,
            cancellationToken);

        if (phone == null)
            throw new ValidationException(
                ErrorCode.PHONENUMBER_NOT_FOUND);

        if (phone.OwnerId != request.CurrentUserId)
            throw new ValidationException(
                ErrorCode.PHONENUMBER_FORBIDDEN);

        phone.Number = request.Number;
        phone.Type = request.Type;
        phone.Label = request.Label;

        _command.Update(phone, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}