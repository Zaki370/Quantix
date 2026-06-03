using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ShippingClass.Commands.UpdateShippingClass;

public class UpdateShippingClassCommandValidator : AbstractValidator<UpdateShippingClassCommand>
{
    public UpdateShippingClassCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SHIPPINGCLASS_ID_REQUIRED.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.SHIPPINGCLASS_NAME_INVALID.Code());

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => x.Description != null)
            .WithErrorCode(ErrorCode.SHIPPINGCLASS_DESCRIPTION_INVALID.Code());

        RuleFor(x => x.BaseRate)
            .GreaterThanOrEqualTo(0)
            .When(x => x.BaseRate.HasValue)
            .WithErrorCode(ErrorCode.SHIPPINGCLASS_BASERATE_INVALID.Code());
    }
}
