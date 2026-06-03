using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Product.Commands.UpdateProduct;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCT_ID_REQUIRED.Code());

        RuleFor(x => x.Slug)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCT_SLUG_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.PRODUCT_SLUG_LENGTH_INVALID.Code());
    }
}
