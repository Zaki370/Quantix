
using Application.Common.Extensions;
using Application.Features.ProductOption.Dtos;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.ProductOption.Commands.CreateProductOption;

public sealed class CreateProductOptionValueDtoValidator
    : AbstractValidator<CreateProductOptionValueDto>
{
    public CreateProductOptionValueDtoValidator()
    {
        RuleFor(x => x.Value)
            .NotEmpty()
            .WithErrorCode(ErrorCode.PRODUCTOPTIONVALUE_VALUE_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.PRODUCTOPTIONVALUE_VALUE_LENGTH_INVALID.Code());

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(ErrorCode.PRODUCTOPTIONVALUE_SORTORDER_INVALID.Code());
    }
}


