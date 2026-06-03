using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Common.Security;

public static class PasswordValidatorExtensions
{
    public static IRuleBuilderOptions<T, string> MustBeValidPassword<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty()
                .WithErrorCode(ErrorCode.PASSWORD_REQUIRED.Code())
            .MinimumLength(PasswordRules.MinLength)
                .WithErrorCode(ErrorCode.PASSWORD_TOO_SHORT.Code())
            .Must(PasswordRules.HasUpper)
                .WithErrorCode(ErrorCode.PASSWORD_NO_UPPER.Code())
            .Must(PasswordRules.HasLower)
                .WithErrorCode(ErrorCode.PASSWORD_NO_LOWER.Code())
            .Must(PasswordRules.HasDigit)
                .WithErrorCode(ErrorCode.PASSWORD_NO_DIGIT.Code())
            .Must(PasswordRules.HasSpecial)
                .WithErrorCode(ErrorCode.PASSWORD_NO_SPECIAL.Code());
    }
}
