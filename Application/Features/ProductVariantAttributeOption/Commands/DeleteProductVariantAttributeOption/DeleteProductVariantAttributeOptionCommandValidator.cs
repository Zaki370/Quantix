namespace Application.Features.ProductVariantAttributeOption.Commands.DeleteProductVariantAttributeOption;

using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

public class DeleteProductVariantAttributeOptionCommandValidator
    : AbstractValidator<DeleteProductVariantAttributeOptionCommand>
{
    public DeleteProductVariantAttributeOptionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEOPTION_ID_REQUIRED.Code());
    }
}
