using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Profile.Commands.UpdateOwnProfile;

public class UpdateOwnProfileCommandValidator
    : AbstractValidator<UpdateOwnerProfileCommand>
{
    public UpdateOwnProfileCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_FIRSTNAME_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.USER_FIRSTNAME_TOO_LONG.Code());

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_LASTNAME_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.USER_LASTNAME_TOO_LONG.Code());

        RuleForEach(x => x.PhoneNumbers)
            .ChildRules(phone =>
            {
                phone.RuleFor(x => x.Number)
                    .NotEmpty()
                    .MaximumLength(30)
                    .WithErrorCode(ErrorCode.PHONENUMBER_TOO_LONG.Code())
                    .Matches(@"^[0-9+\-\s()]*$")
                    .WithErrorCode(ErrorCode.PHONENUMBER_INVALID.Code());

                phone.RuleFor(x => x.Label)
                    .MaximumLength(50)
                    .When(x => !string.IsNullOrWhiteSpace(x.Label));
            });

        RuleFor(x => x.PhoneNumbers)
            .Must(list =>
                list
                    .Select(x => x.Number.Trim())
                    .Distinct()
                    .Count() == list.Count)
            .WithErrorCode(ErrorCode.PHONENUMBER_DUPLICATE.Code());

        RuleForEach(x => x.Addresses)
            .ChildRules(addr =>
            {
                addr.RuleFor(x => x.Street)
                    .NotEmpty()
                    .WithErrorCode(ErrorCode.ADDRESS_STREET_REQUIRED.Code())
                    .MaximumLength(200)
                    .WithErrorCode(ErrorCode.ADDRESS_STREET_TOO_LONG.Code());

                addr.RuleFor(x => x.ZipCode)
                    .NotEmpty()
                    .WithErrorCode(ErrorCode.ADDRESS_POSTALCODE_REQUIRED.Code())
                    .MaximumLength(20)
                    .WithErrorCode(ErrorCode.ADDRESS_POSTALCODE_TOO_LONG.Code());

                addr.RuleFor(x => x.City)
                    .NotEmpty()
                    .WithErrorCode(ErrorCode.ADDRESS_CITY_REQUIRED.Code())
                    .MaximumLength(100)
                    .WithErrorCode(ErrorCode.ADDRESS_CITY_TOO_LONG.Code());

                addr.RuleFor(x => x.Country)
                    .NotEmpty()
                    .WithErrorCode(ErrorCode.ADDRESS_COUNTRY_REQUIRED.Code())
                    .MaximumLength(100)
                    .WithErrorCode(ErrorCode.ADDRESS_COUNTRY_TOO_LONG.Code());
            });

        RuleFor(x => x.Addresses)
            .Must(list => list.Count(a => a.IsDefault) <= 1)
            .WithErrorCode(ErrorCode.ADDRESS_MULTIPLE_DEFAULT_NOT_ALLOWED.Code());
    }
}
