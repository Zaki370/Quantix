using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ProductVariant.Commands.DeleteProductVariant;

public class DeleteProductVariantCommandValidator
    : AbstractValidator<DeleteProductVariantCommand>
{
    public DeleteProductVariantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCTVARIANT_ID_REQUIRED.Code());
    }
}
