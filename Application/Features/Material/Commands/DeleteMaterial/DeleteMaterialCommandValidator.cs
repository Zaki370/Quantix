using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Material.Commands.DeleteMaterial;

public class DeleteMaterialCommandValidator : AbstractValidator<DeleteMaterialCommand>
{
    public DeleteMaterialCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.MATERIAL_ID_REQUIRED.Code());
    }
}
