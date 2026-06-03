using FluentValidation;

namespace Application.Features.ShippingClass.Commands.CreateShippingClass;

public class CreateShippingClassCommandValidator : AbstractValidator<CreateShippingClassCommand>
{
    public CreateShippingClassCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name ist erforderlich.")
            .MaximumLength(200).WithMessage("Name darf maximal 200 Zeichen lang sein.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).When(x => x.Description != null);

        RuleFor(x => x.BaseRate)
            .GreaterThanOrEqualTo(0).WithMessage("Grundpreis darf nicht negativ sein.")
            .When(x => x.BaseRate.HasValue);
    }
}