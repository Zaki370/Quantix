using MediatR;

namespace Application.Features.ProductOption.Commands.DeleteProductOption;

public sealed class DeleteProductOptionCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
