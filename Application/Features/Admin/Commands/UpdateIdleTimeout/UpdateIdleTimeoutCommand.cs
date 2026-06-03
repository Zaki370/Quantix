using MediatR;

namespace Application.Features.Admin.Commands.UpdateIdleTimeout;

public class UpdateIdleTimeoutCommand : IRequest
{
    public int Minutes { get; set; }
}