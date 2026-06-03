using MediatR;

namespace Application.Features.Collection.Commands.DeleteCollection;

public class DeleteCollectionCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}