using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Size.Commands.DeleteSize;

public class DeleteSizeCommandValidator : AbstractValidator<DeleteSizeCommand>
{
    public DeleteSizeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SIZE_ID_REQUIRED.Code());
    }
}
