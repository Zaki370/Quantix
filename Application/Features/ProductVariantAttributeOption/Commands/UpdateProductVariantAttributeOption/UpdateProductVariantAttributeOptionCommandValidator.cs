using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ProductVariantAttributeOption.Commands.UpdateProductVariantAttributeOption;

public class UpdateProductVariantAttributeOptionCommandValidator
    : AbstractValidator<UpdateProductVariantAttributeOptionCommand>
{
    public UpdateProductVariantAttributeOptionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEOPTION_ID_REQUIRED.Code());

        RuleFor(x => x.AttributeDefinitionId)
            .NotEmpty()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEDEFINITION_ID_REQUIRED.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEOPTION_NAME_REQUIRED.Code())
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEOPTION_NAME_TOO_LONG.Code());
    }
}
