using MediatR;

namespace Application.Features.Brand.Commands.DeleteBrand;

public class DeleteBrandCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}