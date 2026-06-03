using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Store.Commands.DeleteStore;

public class DeleteStoreCommandValidator : AbstractValidator<DeleteStoreCommand>
{
    public DeleteStoreCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.STORE_ID_REQUIRED.Code());
    }
}
