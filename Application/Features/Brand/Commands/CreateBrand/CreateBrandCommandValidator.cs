using Application.Common.Extensions;
using Application.Features.Brand.Commands.UpdateBrand;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Brand.Commands.CreateBrand
{
    public class UpdateBrandCommandValidator : AbstractValidator<UpdateBrandCommand>
    {
        public UpdateBrandCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithErrorCode(ErrorCode.BRAND_ID_REQUIRED.Code());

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
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                    .WithErrorCode(ErrorCode.BRAND_LOGOURL_INVALID.Code())
                .When(x => !string.IsNullOrWhiteSpace(x.Logo));
        }
    }
}
