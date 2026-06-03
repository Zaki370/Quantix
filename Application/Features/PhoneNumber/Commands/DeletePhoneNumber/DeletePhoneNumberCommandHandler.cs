using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.PhoneNumber.Commands.DeletePhoneNumber;

public class DeletePhoneNumberCommandHandler : IRequestHandler<DeletePhoneNumberCommand, bool>
{
    private readonly IPhoneNumberRepositoryQuery _query;
    private readonly IPhoneNumberRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public DeletePhoneNumberCommandHandler(
        IPhoneNumberRepositoryQuery query,
        IPhoneNumberRepositoryCommand command,
        IUnitOfWork uow)
    {
        _query = query;
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(DeletePhoneNumberCommand request, CancellationToken ct)
    {
        var phone = await _query.GetByIdAsync(request.PhoneNumberId, ct);

        if (phone == null || phone.OwnerId != request.CurrentUserId)
            throw new ValidationException(ErrorCode.PHONENUMBER_NOT_FOUND);

        // 1. wenn NOT primary → einfach löschen
        if (!phone.IsPrimary)
        {
            _command.Delete(phone, ct);
            await _uow.SaveChangesAsync(ct);
            return true;
        }

        // 2. wenn primary → prüfen ob alternative existiert
        var otherPhones = await _query.GetAllByOwnerIdAsync(
            request.CurrentUserId,
            ct);

        var fallback = otherPhones
            .Where(x => x.Id != phone.Id)
            .FirstOrDefault();

        // 3. löschen primary
        _command.Delete(phone, ct);

        // 4. fallback setzen falls vorhanden
        if (fallback != null)
        {
            fallback.IsPrimary = true;
            _command.Update(fallback, ct);
        }

        await _uow.SaveChangesAsync(ct);

        return true;
    }
}