using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.PhoneNumber.Dtos;
using Application.Features.Profile.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Profile.Queries.GetOwnerProfile;

public class GetOwnerProfileQueryHandler : IRequestHandler<GetOwnerProfileQuery, OwnerProfileDto>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IPhoneNumberRepositoryQuery _phoneQuery;
    private readonly IAddressRepositoryQuery _addressQuery;

    public GetOwnerProfileQueryHandler(
        IUserRepositoryQuery userQuery,
        IPhoneNumberRepositoryQuery phoneQuery,
        IAddressRepositoryQuery addressQuery)
    {
        _userQuery = userQuery;
        _phoneQuery = phoneQuery;
        _addressQuery = addressQuery;
    }

    public async Task<OwnerProfileDto> Handle(GetOwnerProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByIdAsync(request.CurrentUserId, cancellationToken);

        if (user == null)
            throw new ValidationException(ErrorCode.USER_NOT_FOUND);

        var phones = await _phoneQuery.GetAllByOwnerIdAsync(request.CurrentUserId, cancellationToken);
        var addresses = await _addressQuery.GetByOwnerAsync(request.CurrentUserId, AddressOwnerType.User, cancellationToken);

        return new OwnerProfileDto
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumbers = phones.Select(x => new PhoneNumberDto
            {
                Id = x.Id,
                Number = x.Number,
                Type = x.Type,
                Label = x.Label,
                IsPrimary = x.IsPrimary
            }).ToList(),
            Addresses = addresses.Select(x => new ProfileAddressDto
            {
                Id = x.Id,
                Street = x.Street,
                ZipCode = x.ZipCode,
                City = x.City,
                Country = x.Country,
                IsDefault = x.IsDefault
            }).ToList()
        };
    }
}