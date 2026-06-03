using Application.Common.Extensions;
using Application.Features.VariantImage.Commands.DeleteVariantImage;
using Domain.Enums;
using FluentValidation;

public class DeleteVariantImageCommandValidator : AbstractValidator<DeleteVariantImageCommand>
{
    public DeleteVariantImageCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.VARIANTIMAGE_ID_REQUIRED.Code());
    }
}
