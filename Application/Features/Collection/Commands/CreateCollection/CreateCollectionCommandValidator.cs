using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Collection.Commands.CreateCollection;

public class CreateCollectionCommandValidator : AbstractValidator<CreateCollectionCommand>
{
    public CreateCollectionCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.COLLECTION_NAME_REQUIRED.Code())
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.COLLECTION_NAME_TOO_LONG.Code());

        RuleFor(x => x.Description)
            .MaximumLength(2000)
                .WithErrorCode(ErrorCode.COLLECTION_DESCRIPTION_TOO_LONG.Code())
            .When(x => x.Description != null);

        //RuleFor(x => x.Slug)
        //    .MaximumLength(200)
        //        .WithErrorCode(ErrorCode.COLLECTION_SLUG_TOO_LONG.Code())
        //    .Matches("^[a-z0-9-]+$")
        //        .WithErrorCode(ErrorCode.COLLECTION_SLUG_INVALID.Code())
        //    .When(x => !string.IsNullOrWhiteSpace(x.Slug));

        RuleFor(x => x.ImageUrl)
            .MaximumLength(2048)
                .WithErrorCode(ErrorCode.COLLECTION_IMAGEURL_TOO_LONG.Code())
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .WithErrorCode(ErrorCode.COLLECTION_IMAGEURL_INVALID.Code())
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
    }
}
