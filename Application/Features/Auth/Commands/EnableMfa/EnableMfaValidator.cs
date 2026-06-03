using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Auth.Commands.EnableMfa;

public class EnableMfaValidator : AbstractValidator<EnableMfaCommand>
{
    public EnableMfaValidator()
    {
        When(x => !string.IsNullOrEmpty(x.Code), () =>
        {
            RuleFor(x => x.Code)
                .Matches(@"^\d{6}$")
                .WithErrorCode(ErrorCode.AUTH_MFA_CODE_INVALID.Code());
        });
    }
}
