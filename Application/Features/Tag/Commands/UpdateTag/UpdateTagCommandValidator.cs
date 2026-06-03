using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Tag.Commands.UpdateTag;

public class UpdateTagCommandValidator : AbstractValidator<UpdateTagCommand>
{
    public UpdateTagCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.TAG_ID_REQUIRED.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.TAG_NAME_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.TAG_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Slug)
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.TAG_SLUG_LENGTH_INVALID.Code())
            .Matches("^[a-z0-9-]+$")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug))
            .WithErrorCode(ErrorCode.TAG_SLUG_INVALID.Code());
    }
}
