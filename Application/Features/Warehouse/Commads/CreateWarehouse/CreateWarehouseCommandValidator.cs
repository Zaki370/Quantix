using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Warehouse.Commads.CreateWarehouse;

public class CreateWarehouseCommandValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithErrorCode(ErrorCode.WAREHOUSE_NAME_REQUIRED.Code())
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.WAREHOUSE_NAME_TOO_LONG.Code());

        RuleFor(x => x.Code)
            .MaximumLength(50)
            .WithErrorCode(ErrorCode.WAREHOUSE_CODE_TOO_LONG.Code());

        RuleFor(x => x.Location)
            .MaximumLength(200)
            .WithErrorCode(ErrorCode.WAREHOUSE_LOCATION_TOO_LONG.Code());

        // AddressId validieren (falls Pflicht)
        RuleFor(x => x.AddressId)
            .NotEmpty()
            .WithErrorCode(ErrorCode.WAREHOUSE_ADDRESS_REQUIRED.Code());
    }
}
