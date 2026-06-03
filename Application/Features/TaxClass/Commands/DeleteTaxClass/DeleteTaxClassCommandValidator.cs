using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.TaxClass.Commands.DeleteTaxClass;

public class DeleteTaxClassCommandValidator : AbstractValidator<DeleteTaxClassCommand>
{
    public DeleteTaxClassCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.TAXCLASS_ID_REQUIRED.Code());
    }
}
