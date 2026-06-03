using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Brand.Commands.DeleteBrand;

public class DeleteBrandCommandValidator : AbstractValidator<DeleteBrandCommand>
{
    public DeleteBrandCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.BRAND_ID_REQUIRED.Code());
    }
}
