using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Brand.Commands.CreateBrand;

public class CreateBrandCommandValidator : AbstractValidator<CreateBrandCommand>
{
    public CreateBrandCommandValidator()
    {           
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(ErrorCode.BRAND_NAME_REQUIRED.Code())
            .MaximumLength(200)
                .WithErrorCode(ErrorCode.BRAND_NAME_TOO_LONG.Code());

        RuleFor(x => x.Description)
            .MaximumLength(1000)
                .WithErrorCode(ErrorCode.BRAND_DESCRIPTION_TOO_LONG.Code())
            .When(x => x.Description != null);

        RuleFor(x => x.Logo)
            .MaximumLength(2048)
                .WithErrorCode(ErrorCode.BRAND_LOGOURL_TOO_LONG.Code())
            .Must(BeValidUrl)
                .WithErrorCode(ErrorCode.BRAND_LOGOURL_INVALID.Code())
            .When(x => !string.IsNullOrWhiteSpace(x.Logo));
    }

    private bool BeValidUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}
