using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Tag.Commands.DeleteTag;

public class DeleteTagCommandValidator : AbstractValidator<DeleteTagCommand>
{
    public DeleteTagCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.TAG_ID_REQUIRED.Code());
    }
}
