using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ProductOption.Commands.DeleteProductOption;

public sealed class DeleteProductOptionCommandValidator
    : AbstractValidator<DeleteProductOptionCommand>
{
    public DeleteProductOptionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCTOPTION_ID_REQUIRED.Code());
    }
}
