using MediatR;

namespace Application.Features.ProductVariant.Commands.DeleteProductVariant;

public class DeleteProductVariantCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
