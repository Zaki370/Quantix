using FluentValidation;

namespace Application.Features.Users.Commands.DisableMfa;

public sealed class DisableMfaCommandValidator : AbstractValidator<DisableMfaCommand>
{
    public DisableMfaCommandValidator()
    {
        // Kein Input im Command → keine Validierung notwendig
    }
}
