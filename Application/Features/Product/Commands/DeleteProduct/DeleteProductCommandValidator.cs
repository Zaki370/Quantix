using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Product.Commands.DeleteProduct;

public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCT_ID_REQUIRED.Code());
    }
}

