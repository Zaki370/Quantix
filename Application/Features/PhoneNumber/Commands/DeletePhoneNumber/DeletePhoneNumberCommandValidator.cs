namespace Application.Features.PhoneNumber.Commands.DeletePhoneNumber;

using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

public class DeletePhoneNumberCommandValidator : AbstractValidator<DeletePhoneNumberCommand>
{
    public DeletePhoneNumberCommandValidator()
    {
        RuleFor(x => x.CurrentUserId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.USER_ID_REQUIRED.Code());

        RuleFor(x => x.PhoneNumberId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PHONENUMBER_ID_REQUIRED.Code());
    }
}