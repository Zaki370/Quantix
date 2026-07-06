using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Product.Commands.CreateProduct;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Slug)
            .NotEmpty()
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.PRODUCT_SLUG_INVALID.Code());

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCT_CATEGORY_REQUIRED.Code());

        RuleFor(x => x.BrandId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCT_BRAND_REQUIRED.Code());
    }
}