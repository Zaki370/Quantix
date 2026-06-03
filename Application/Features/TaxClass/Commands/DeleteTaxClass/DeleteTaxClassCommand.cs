using MediatR;

namespace Application.Features.TaxClass.Commands.DeleteTaxClass;

public class DeleteTaxClassCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}