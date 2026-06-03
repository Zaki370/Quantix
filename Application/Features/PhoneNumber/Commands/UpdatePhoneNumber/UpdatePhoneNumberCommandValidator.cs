using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.PhoneNumber.Commands.UpdatePhoneNumber;

public class UpdatePhoneNumberCommandValidator
    : AbstractValidator<UpdatePhoneNumberCommand>
{
    public UpdatePhoneNumberCommandValidator()
    {
        RuleFor(x => x.Number)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PHONENUMBER_REQUIRED.Code())
            .MaximumLength(30)
            .WithErrorCode(ErrorCode.PHONENUMBER_TOO_LONG.Code());

        RuleFor(x => x.Label)
            .MaximumLength(50)
            .WithErrorCode(ErrorCode.PHONENUMBER_LABEL_TOO_LONG.Code());
    }
}