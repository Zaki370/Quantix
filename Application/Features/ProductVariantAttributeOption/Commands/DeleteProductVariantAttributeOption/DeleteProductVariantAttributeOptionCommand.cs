namespace Application.Features.ProductVariantAttributeOption.Commands.DeleteProductVariantAttributeOption;

using MediatR;

public class DeleteProductVariantAttributeOptionCommand
    : IRequest<bool>
{
    public Guid Id { get; set; }
}
