using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Color.Commands.UpdateColor;

public class UpdateColorCommandValidator : AbstractValidator<UpdateColorCommand>
{
    public UpdateColorCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLOR_ID_REQUIRED.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.COLOR_NAME_REQUIRED.Code())
            .MaximumLength(100)
                .WithErrorCode(ErrorCode.COLOR_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Code)
            .NotEmpty()
                .WithErrorCode(ErrorCode.COLOR_CODE_REQUIRED.Code())
            .MaximumLength(20)
                .WithErrorCode(ErrorCode.COLOR_CODE_LENGTH_INVALID.Code());

        RuleFor(x => x.HexCode)
            .MaximumLength(20)
                .WithErrorCode(ErrorCode.COLOR_HEXCODE_LENGTH_INVALID.Code());

        RuleFor(x => x.RgbCode)
            .MaximumLength(30)
                .WithErrorCode(ErrorCode.COLOR_RGBCODE_LENGTH_INVALID.Code());

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0)
                .WithErrorCode(ErrorCode.COLOR_DISPLAYORDER_INVALID.Code());
    }
}
