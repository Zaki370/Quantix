using MediatR;

namespace Application.Features.ShippingClass.Commands.DeleteShippingClass;

public class DeleteShippingClassCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}