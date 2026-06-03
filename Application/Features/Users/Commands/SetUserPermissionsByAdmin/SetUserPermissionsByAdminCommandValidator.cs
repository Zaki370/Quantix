using FluentValidation;

namespace Application.Features.Users.Commands.SetUserPermissionsByAdmin;

public class SetUserPermissionsByAdminCommandValidator : AbstractValidator<SetUserPermissionsByAdminCommand>
{
    public SetUserPermissionsByAdminCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("User id is required.");

        RuleFor(x => x.Permissions)
            .NotNull().WithMessage("Permissions list must not be null.");

        RuleForEach(x => x.Permissions)
            .NotEmpty().WithMessage("Permission name must not be empty.");
    }
}
