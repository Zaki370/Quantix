using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Addresses.Commands.UpdateAddress;

public class UpdateAddressValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_ID_REQUIRED.Code());

        RuleFor(x => x.FirstName)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_FIRSTNAME_REQUIRED.Code())
            .MaximumLength(100).WithErrorCode(ErrorCode.ADDRESS_FIRSTNAME_TOO_LONG.Code());

        RuleFor(x => x.LastName)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_LASTNAME_REQUIRED.Code())
            .MaximumLength(100).WithErrorCode(ErrorCode.ADDRESS_LASTNAME_TOO_LONG.Code());

        RuleFor(x => x.Street)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_STREET_REQUIRED.Code())
            .MaximumLength(255).WithErrorCode(ErrorCode.ADDRESS_STREET_TOO_LONG.Code());

        RuleFor(x => x.City)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_CITY_REQUIRED.Code())
            .MaximumLength(100).WithErrorCode(ErrorCode.ADDRESS_CITY_TOO_LONG.Code());

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_POSTALCODE_REQUIRED.Code())
            .MaximumLength(20).WithErrorCode(ErrorCode.ADDRESS_POSTALCODE_TOO_LONG.Code());

        RuleFor(x => x.Country)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_COUNTRY_REQUIRED.Code())
            .MaximumLength(100).WithErrorCode(ErrorCode.ADDRESS_COUNTRY_TOO_LONG.Code());

        // Optional: OwnerId & OwnerType dürfen NICHT geändert werden
        RuleFor(x => x.OwnerId)
            .NotEmpty().WithErrorCode(ErrorCode.ADDRESS_OWNER_REQUIRED.Code());

        RuleFor(x => x.OwnerType)
            .IsInEnum().WithErrorCode(ErrorCode.ADDRESS_OWNERTYPE_INVALID.Code());
    }
}
