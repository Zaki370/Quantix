using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.TaxClass.Commands.CreateTaxClass;

public class CreateTaxClassCommandValidator : AbstractValidator<CreateTaxClassCommand>
{
    public CreateTaxClassCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.TAXCLASS_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.TAXCLASS_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Rate)
            .InclusiveBetween(0, 100)
            .WithErrorCode(ErrorCode.TAXCLASS_RATE_INVALID.Code());

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => x.Description != null)
            .WithErrorCode(ErrorCode.TAXCLASS_DESCRIPTION_LENGTH_INVALID.Code());
    }
}
