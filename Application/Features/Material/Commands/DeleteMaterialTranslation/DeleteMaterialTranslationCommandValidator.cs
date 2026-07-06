using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Material.Commands.DeleteMaterialTranslation;

public class DeleteMaterialTranslationCommandValidator
    : AbstractValidator<DeleteMaterialTranslationCommand>
{
    public DeleteMaterialTranslationCommandValidator()
    {
        RuleFor(x => x.MaterialId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.MATERIAL_ID_REQUIRED.Code());

        RuleFor(x => x.Language)
            .IsInEnum()
            .WithErrorCode(ErrorCode.LANGUAGE_INVALID.Code());
    }
}