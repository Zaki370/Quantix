using Application.Common.Extensions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.PhoneNumber.Commands.SetPrimaryPhoneNumber;

public class SetPrimaryPhoneNumberCommandHandler : IRequestHandler<SetPrimaryPhoneNumberCommand, bool>
{
    private readonly IPhoneNumberRepositoryQuery _phoneQuery;
    private readonly IPhoneNumberRepositoryCommand _phoneCommand;
    private readonly IUnitOfWork _unitOfWork;

    public SetPrimaryPhoneNumberCommandHandler(
        IPhoneNumberRepositoryQuery phoneQuery,
        IPhoneNumberRepositoryCommand phoneCommand,
        IUnitOfWork unitOfWork)
    {
        _phoneQuery = phoneQuery;
        _phoneCommand = phoneCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(SetPrimaryPhoneNumberCommand request, CancellationToken ct)
    {
        // 1. current primary holen
        var currentPrimary = await _phoneQuery.GetPrimaryByOwnerIdAsync(
            request.CurrentUserId,
            ct);

        // 2. neue nummer holen
        var newPrimary = await _phoneQuery.GetByIdAsync(
            request.PhoneNumberId,
            ct);

        if (newPrimary == null)
            throw new Exception(ErrorCode.PHONENUMBER_NOT_FOUND.Code());

        if (newPrimary.OwnerId != request.CurrentUserId)
            throw new Exception(ErrorCode.PHONENUMBER_FORBIDDEN.Code());

        // 3. wenn schon primary → nichts tun
        if (currentPrimary?.Id == newPrimary.Id)
            return true;

        // 4. old primary deaktivieren
        if (currentPrimary != null)
        {
            currentPrimary.IsPrimary = false;
            _phoneCommand.Update(currentPrimary, ct);
        }

        // 5. new primary setzen
        newPrimary.IsPrimary = true;
        _phoneCommand.Update(newPrimary, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return true;
    }
}