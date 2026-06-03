namespace Application.Features.ProductVariantAttributeDefinition.Commands.DeleteProductVariantAttributeDefinition;

using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

public class DeleteProductVariantAttributeDefinitionCommandValidator
    : AbstractValidator<DeleteProductVariantAttributeDefinitionCommand>
{
    public DeleteProductVariantAttributeDefinitionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
                .WithErrorCode(ErrorCode.PRODUCTATTRIBUTEDEFINITION_ID_REQUIRED.Code());
    }
}
