using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Auth.Queries.VerifyMfa;

public class VerifyMfaQueryValidator : AbstractValidator<VerifyMfaQuery>
{
    public VerifyMfaQueryValidator()
    {
        RuleFor(x => x.MfaToken)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_MFA_TOKEN_REQUIRED.Code());

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithErrorCode(ErrorCode.AUTH_MFA_CODE_REQUIRED.Code())
            .Matches(@"^\d{6}$")
            .WithErrorCode(ErrorCode.AUTH_MFA_CODE_INVALID.Code());
    }
}
