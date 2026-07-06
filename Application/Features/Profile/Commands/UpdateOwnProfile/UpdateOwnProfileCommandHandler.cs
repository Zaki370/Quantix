using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Customers;
using Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Profile.Commands.UpdateOwnProfile;

public class UpdateOwnProfileCommandHandler : IRequestHandler<UpdateOwnerProfileCommand, bool>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IPhoneNumberRepositoryQuery _phoneQuery;
    private readonly IPhoneNumberRepositoryCommand _phoneCommand;
    private readonly IAddressRepositoryQuery _addressQuery;
    private readonly IAddressRepositoryCommand _addressCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPhoneNumberNormalizer _normalizer;
    private readonly ILogger<UpdateOwnProfileCommandHandler> _logger;

    public UpdateOwnProfileCommandHandler(
        IUserRepositoryQuery userQuery,
        IPhoneNumberRepositoryQuery phoneQuery,
        IPhoneNumberRepositoryCommand phoneCommand,
        IAddressRepositoryQuery addressQuery,
        IAddressRepositoryCommand addressCommand,
        IUnitOfWork unitOfWork,
        IPhoneNumberNormalizer normalizer,
        ILogger<UpdateOwnProfileCommandHandler> logger)
    {
        _userQuery = userQuery;
        _phoneQuery = phoneQuery;
        _phoneCommand = phoneCommand;
        _addressQuery = addressQuery;
        _addressCommand = addressCommand;
        _unitOfWork = unitOfWork;
        _normalizer = normalizer;
        _logger = logger;
    }

    public async Task<bool> Handle(UpdateOwnerProfileCommand request, CancellationToken ct)
    {
        _logger.LogDebug("UpdateOwnProfile start for UserId {UserId}", request.CurrentUserId);

        var user = await _userQuery.GetByIdAsync(request.CurrentUserId, ct);

        if (user == null)
        {
            _logger.LogWarning("UpdateOwnProfile: user {UserId} not found", request.CurrentUserId);
            throw new ValidationException(ErrorCode.USER_NOT_FOUND);
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.UpdatedAt = DateTime.UtcNow;

        await SyncPhoneNumbersAsync(request, user.Id, ct);
        await SyncAddressesAsync(request, user.Id, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogDebug("UpdateOwnProfile completed for UserId {UserId}", user.Id);

        return true;
    }

    private async Task SyncPhoneNumbersAsync(UpdateOwnerProfileCommand request, Guid userId, CancellationToken ct)
    {
        var normalizedIncoming = request.PhoneNumbers
            .Select(x => _normalizer.Normalize(x.Number.Trim()))
            .ToList();

        if (normalizedIncoming.Count != normalizedIncoming.Distinct().Count())
            throw new ValidationException(ErrorCode.PHONENUMBER_DUPLICATE);

        var primaryCount = request.PhoneNumbers.Count(x => x.IsPrimary);
        if (primaryCount > 1)
            throw new ValidationException(ErrorCode.PHONENUMBER_MULTIPLE_PRIMARY_NOT_ALLOWED);

        var existing = await _phoneQuery.GetAllByOwnerIdAsync(userId, ct);
        var incomingNumbers = normalizedIncoming.ToHashSet();

        foreach (var phone in existing.Where(x => !incomingNumbers.Contains(x.Number)))
        {
            _logger.LogInformation("Phone DELETE {PhoneId} ({Number}) user {UserId}", phone.Id, phone.Number, userId);
            _phoneCommand.Delete(phone, ct);
        }

        foreach (var dto in request.PhoneNumbers)
        {
            var normalized = _normalizer.Normalize(dto.Number.Trim());
            var match = existing.FirstOrDefault(x => x.Number == normalized);

            if (match == null)
            {
                _logger.LogInformation("Phone ADD {Number} user {UserId}", normalized, userId);
                await _phoneCommand.AddAsync(new Domain.Entities.Customers.PhoneNumber
                {
                    Id = Guid.NewGuid(),
                    OwnerId = userId,
                    Number = normalized,
                    Type = dto.Type,
                    Label = dto.Label,
                    IsPrimary = dto.IsPrimary
                }, ct);
            }
            else
            {
                _logger.LogInformation("Phone UPDATE {PhoneId} user {UserId}", match.Id, userId);
                match.Type = dto.Type;
                match.Label = dto.Label;
                match.IsPrimary = dto.IsPrimary;
                match.Number = normalized;
                _phoneCommand.Update(match, ct);
            }
        }

        if (primaryCount == 0 && request.PhoneNumbers.Count > 0)
        {
            var first = await _phoneQuery.GetPrimaryByOwnerIdAsync(userId, ct);
            if (first != null)
            {
                first.IsPrimary = true;
                _phoneCommand.Update(first, ct);
            }
        }
    }

    private async Task SyncAddressesAsync(UpdateOwnerProfileCommand request, Guid userId, CancellationToken ct)
    {
        var defaultCount = request.Addresses.Count(x => x.IsDefault);
        if (defaultCount > 1)
            throw new ValidationException(ErrorCode.ADDRESS_MULTIPLE_DEFAULT_NOT_ALLOWED);

        var existing = (await _addressQuery.GetByOwnerAsync(userId, AddressOwnerType.User, ct)).ToList();

        var incomingIds = request.Addresses
            .Where(x => x.Id.HasValue)
            .Select(x => x.Id!.Value)
            .ToHashSet();

        foreach (var address in existing.Where(x => !incomingIds.Contains(x.Id)))
        {
            _logger.LogInformation("Address DELETE {AddressId} user {UserId}", address.Id, userId);
            _addressCommand.Delete(address, ct);
        }

        foreach (var dto in request.Addresses)
        {
            var street = dto.Street?.Trim() ?? string.Empty;
            var city = dto.City?.Trim() ?? string.Empty;
            var hasRequiredFields = !string.IsNullOrWhiteSpace(street) && !string.IsNullOrWhiteSpace(city);

            if (dto.Id.HasValue)
            {
                var match = existing.FirstOrDefault(x => x.Id == dto.Id.Value);

                if (match == null)
                {
                    _logger.LogWarning("Address UPDATE: id {AddressId} not found for user {UserId}", dto.Id, userId);
                    throw new ValidationException(ErrorCode.ADDRESS_NOT_FOUND);
                }

                if (!hasRequiredFields)
                {
                    _logger.LogInformation("Address DELETE {AddressId} (Street/City cleared) user {UserId}", match.Id, userId);
                    _addressCommand.Delete(match, ct);
                    continue;
                }

                _logger.LogInformation("Address UPDATE {AddressId} user {UserId}", match.Id, userId);
                match.Street = street;
                match.ZipCode = dto.ZipCode?.Trim() ?? string.Empty;
                match.City = city;
                match.Country = dto.Country?.Trim() ?? string.Empty;
                match.IsDefault = dto.IsDefault;
                match.UpdatedAt = DateTime.UtcNow;
                _addressCommand.Update(match, ct);
            }
            else
            {
                if (!hasRequiredFields)
                {
                    _logger.LogWarning("Address ADD skipped (empty Street/City) user {UserId}", userId);
                    continue;
                }

                _logger.LogInformation("Address ADD user {UserId}", userId);
                await _addressCommand.AddAsync(new Address
                {
                    Id = Guid.NewGuid(),
                    OwnerId = userId,
                    OwnerType = AddressOwnerType.User,
                    Street = street,
                    ZipCode = dto.ZipCode?.Trim() ?? string.Empty,
                    City = city,
                    Country = dto.Country?.Trim() ?? string.Empty,
                    IsDefault = dto.IsDefault,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }, ct);
            }
        }

        if (defaultCount == 0 && request.Addresses.Count > 0)
        {
            var firstRemaining = existing.FirstOrDefault(x => incomingIds.Contains(x.Id));
            if (firstRemaining != null)
            {
                firstRemaining.IsDefault = true;
                _addressCommand.Update(firstRemaining, ct);
            }
        }
    }
}
