namespace Application.Features.ProductVariantAttributeDefinition.Commands.CreateProductVariantAttributeDefinition;

using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

public class CreateProductVariantAttributeDefinitionCommandValidator
    : AbstractValidator<CreateProductVariantAttributeDefinitionCommand>
{
    public CreateProductVariantAttributeDefinitionCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEDEFINITION_NAME_REQUIRED.Code())
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEDEFINITION_NAME_TOO_LONG.Code());

        RuleFor(x => x.Code)
            .NotEmpty()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEDEFINITIONCODE_REQUIRED.Code())
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEDEFINITION_CODE_TOO_LONG.Code());

        RuleFor(x => x.Type)
            .IsInEnum()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEDEFINITION_TYPE_INVALID.Code());
    }
}
