using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Unit.Commands.DeleteUnit;

public class DeleteUnitCommandValidator : AbstractValidator<DeleteUnitCommand>
{
    public DeleteUnitCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.UNIT_ID_REQUIRED.Code());
    }
}
