using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Store.Commands.UpdateStore;

public class UpdateStoreCommandValidator : AbstractValidator<UpdateStoreCommand>
{
    public UpdateStoreCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
                .WithErrorCode(ErrorCode.STORE_ID_REQUIRED.Code());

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
