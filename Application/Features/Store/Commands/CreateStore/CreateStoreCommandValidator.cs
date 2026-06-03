using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Store.Commands.CreateStore;

public class CreateStoreCommandValidator : AbstractValidator<CreateStoreCommand>
{
    public CreateStoreCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.STORE_NAME_REQUIRED.Code())
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.STORE_NAME_TOO_LONG.Code());

        RuleFor(x => x.Code)
            .MaximumLength(50)
                .WithErrorCode(ErrorCode.STORE_CODE_TOO_LONG.Code())
            .When(x => x.Code != null);

        RuleFor(x => x.IsActive)
            .NotNull()
                .WithErrorCode(ErrorCode.STORE_ISACTIVE_REQUIRED.Code());
    }
}
