using Application.Common.Extensions;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Warehouse.Commads.DeleteWarehouse;

public sealed class DeleteWarehouseCommandValidator
    : AbstractValidator<DeleteWarehouseCommand>
{
    public DeleteWarehouseCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode(ErrorCode.WAREHOUSE_ID_REQUIRED.Code());
    }
}
