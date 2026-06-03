using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.VariantImage.Commands.UpdateVariantImage;

public class UpdateVariantImageCommandValidator : AbstractValidator<UpdateVariantImageCommand>
{
    public UpdateVariantImageCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTIMAGE_ID_REQUIRED.Code());

        RuleFor(x => x.Url)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTIMAGE_URL_REQUIRED.Code())
            .MaximumLength(500)
            .WithErrorCode(ErrorCode.VARIANTIMAGE_URL_LENGTH_INVALID.Code());

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(ErrorCode.VARIANTIMAGE_DISPLAYORDER_INVALID.Code());
    }
}
