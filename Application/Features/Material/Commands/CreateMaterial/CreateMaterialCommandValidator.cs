using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Material.Commands.CreateMaterial;

public class CreateMaterialCommandValidator : AbstractValidator<CreateMaterialCommand>
{
    public CreateMaterialCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.MATERIAL_NAME_REQUIRED.Code())
            .MaximumLength(100)
                .WithErrorCode(ErrorCode.MATERIAL_NAME_LENGTH_INVALID.Code());

        RuleFor(x => x.Description)
            .MaximumLength(500)
                .WithErrorCode(ErrorCode.MATERIAL_DESCRIPTION_LENGTH_INVALID.Code());

        RuleFor(x => x.CareInstructions)
            .MaximumLength(500)
                .WithErrorCode(ErrorCode.MATERIAL_CAREINSTRUCTIONS_LENGTH_INVALID.Code());
    }
}
