namespace Application.Features.ProductVariantAttributeDefinition.Commands.DeleteProductVariantAttributeDefinition;

using MediatR;

public class DeleteProductVariantAttributeDefinitionCommand
    : IRequest<bool>
{
    public Guid Id { get; set; }
}
