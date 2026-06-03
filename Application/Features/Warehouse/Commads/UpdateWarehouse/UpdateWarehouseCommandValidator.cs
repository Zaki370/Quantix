using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Warehouse.Commads.UpdateWarehouse;

public class UpdateWarehouseCommandValidator : AbstractValidator<UpdateWarehouseCommand>
{
    public UpdateWarehouseCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.WAREHOUSE_ID_REQUIRED.Code());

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
