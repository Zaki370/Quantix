using MediatR;

namespace Application.Features.Tag.Commands.DeleteTag;

public class DeleteTagCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}