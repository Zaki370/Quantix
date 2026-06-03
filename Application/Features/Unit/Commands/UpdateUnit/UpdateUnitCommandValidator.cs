using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Unit.Commands.UpdateUnit;

public class UpdateUnitCommandValidator : AbstractValidator<UpdateUnitCommand>
{
    public UpdateUnitCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.UNIT_ID_REQUIRED.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.UNIT_NAME_REQUIRED.Code())
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.UNIT_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Symbol)
            .NotEmpty()
            .WithErrorCode(ErrorCode.UNIT_SYMBOL_REQUIRED.Code())
            .MaximumLength(10)
            .WithErrorCode(ErrorCode.UNIT_SYMBOL_LENGTH_INVALID.Code());

        RuleFor(x => x.Category)
            .MaximumLength(100)
            .WithErrorCode(ErrorCode.UNIT_CATEGORY_LENGTH_INVALID.Code());

        RuleFor(x => x.ConversionFactor)
            .GreaterThan(0)
            .When(x => x.ConversionFactor != null)
            .WithErrorCode(ErrorCode.UNIT_CONVERSIONFACTOR_INVALID.Code());

        RuleFor(x => x.DecimalPlaces)
            .InclusiveBetween(0, 6)
            .When(x => x.DecimalPlaces != null)
            .WithErrorCode(ErrorCode.UNIT_DECIMALPLACES_INVALID.Code());
    }
}
