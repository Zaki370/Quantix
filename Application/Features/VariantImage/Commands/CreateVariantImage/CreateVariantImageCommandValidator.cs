using Application.Common.Extensions;
using Application.Features.VariantImage.Commands.CreateVariantImage;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.VariantImage.Commands.CreateVariantImage;

public class CreateVariantImageCommandValidator : AbstractValidator<CreateVariantImageCommand>
{
    public CreateVariantImageCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTIMAGE_VARIANTID_REQUIRED.Code());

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
