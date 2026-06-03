using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ShippingClass.Commands.DeleteShippingClass;

public class DeleteShippingClassCommandValidator : AbstractValidator<DeleteShippingClassCommand>
{
    public DeleteShippingClassCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.SHIPPINGCLASS_ID_REQUIRED.Code());
    }
}
