using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.PhoneNumber.Commands.SetPrimaryPhoneNumber;

public class SetPrimaryPhoneNumberCommandValidator : AbstractValidator<SetPrimaryPhoneNumberCommand>
{
    public SetPrimaryPhoneNumberCommandValidator()
    {
        RuleFor(x => x.CurrentUserId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_ID_REQUIRED.Code());

        RuleFor(x => x.PhoneNumberId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PHONENUMBER_ID_REQUIRED.Code());
    }
}