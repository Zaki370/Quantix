namespace Application.Features.ProductVariantAttributeOption.Commands.CreateProductVariantAttributeOption;

using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

public class CreateProductVariantAttributeOptionCommandValidator
    : AbstractValidator<CreateProductVariantAttributeOptionCommand>
{
    public CreateProductVariantAttributeOptionCommandValidator()
    {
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
