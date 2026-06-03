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
            .WithErrorCode(ErrorCode.PRODUCT_SLUG_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.PRODUCT_SLUG_LENGTH_INVALID.Code());
    }
}
