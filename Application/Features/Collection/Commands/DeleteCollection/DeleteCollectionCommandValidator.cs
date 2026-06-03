using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Collection.Commands.DeleteCollection;

public class DeleteCollectionCommandValidator : AbstractValidator<DeleteCollectionCommand>
{
    public DeleteCollectionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.COLLECTION_ID_REQUIRED.Code());
    }
}
