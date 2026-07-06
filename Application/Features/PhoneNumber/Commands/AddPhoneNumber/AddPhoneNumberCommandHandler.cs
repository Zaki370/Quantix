using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.PhoneNumber.Commands.AddPhoneNumber;

public class AddPhoneNumberCommandHandler : IRequestHandler<AddPhoneNumberCommand, bool>
{
    private readonly IPhoneNumberRepositoryQuery _query;
    private readonly IPhoneNumberRepositoryCommand _command;
    private readonly IUnitOfWork _uow;
    private readonly IPhoneNumberNormalizer _normalizer;

    public AddPhoneNumberCommandHandler(
        IPhoneNumberRepositoryQuery query,
        IPhoneNumberRepositoryCommand command,
        IUnitOfWork uow,
        IPhoneNumberNormalizer normalizer)
    {
        _query = query;
        _command = command;
        _uow = uow;
        _normalizer = normalizer;
    }

    public async Task<bool> Handle(AddPhoneNumberCommand request, CancellationToken ct)
    {
        var normalizedNumber = _normalizer.Normalize(request.Number);

        // 1. duplicate check (normalized!)
        var exists = await _query.ExistsAsync(
            request.CurrentUserId,
            normalizedNumber,
            ct);

        if (exists)
            throw new ValidationException(ErrorCode.PHONENUMBER_ALREADY_EXISTS);

        // 2. optional: old primary unsetting
        if (request.IsPrimary)
        {
            var currentPrimary = await _query.GetPrimaryByOwnerIdAsync(
                request.CurrentUserId,
                ct);

            if (currentPrimary != null)
            {
                currentPrimary.IsPrimary = false;
                _command.Update(currentPrimary, ct);
            }
        }

        // 3. create entity
        var phone = new Domain.Entities.Customers.PhoneNumber
        {
            Id = Guid.NewGuid(),
            OwnerId = request.CurrentUserId,
            Number = normalizedNumber,
            Type = request.Type,
            Label = request.Label,
            IsPrimary = request.IsPrimary
        };

        await _command.AddAsync(phone, ct);

        // 4. single transaction commit
        await _uow.SaveChangesAsync(ct);

        return true;
    }
}
