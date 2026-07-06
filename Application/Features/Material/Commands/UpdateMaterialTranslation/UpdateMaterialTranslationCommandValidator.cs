using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Material.Commands.UpdateMaterialTranslation;

public class UpdateMaterialTranslationCommandValidator
    : AbstractValidator<UpdateMaterialTranslationCommand>
{
    public UpdateMaterialTranslationCommandValidator()
    {
        RuleFor(x => x.MaterialId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.MATERIAL_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.MATERIAL_TRANSLATION_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.MATERIAL_TRANSLATION_NAME_TOO_LONG.Code());

        RuleFor(x => x.Description)
            .MaximumLength(4000)
            .WithErrorCode(ErrorCode.MATERIAL_TRANSLATION_DESCRIPTION_TOO_LONG.Code());
    }
}