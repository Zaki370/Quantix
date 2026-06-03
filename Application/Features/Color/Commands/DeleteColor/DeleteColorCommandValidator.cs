using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Color.Commands.DeleteColor;

public class DeleteColorCommandValidator : AbstractValidator<DeleteColorCommand>
{
    public DeleteColorCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLOR_ID_REQUIRED.Code());
    }
}
