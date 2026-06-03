using FluentValidation;

namespace Application.Features.Roles.Commands.SetRolePermissions;

public class SetRolePermissionsCommandValidator : AbstractValidator<SetRolePermissionsCommand>
{
    public SetRolePermissionsCommandValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role id is required.");

        RuleFor(x => x.Permissions)
            .NotNull().WithMessage("Permissions list must not be null.");
    }
}
