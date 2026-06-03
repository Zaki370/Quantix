using Application.Common.Interfaces.Repositories;
using Application.Features.Users.Dtos;
using MediatR;

namespace Application.Features.Users.Queries.GetInfoByToken;

public class GetInfoByTokenQueryHandler : IRequestHandler<GetInfoByTokenQuery, TokenInfoResponse>
{
    private readonly IInviteTokenRepositoryQuery _inviteTokenQuery;

    public GetInfoByTokenQueryHandler(IInviteTokenRepositoryQuery inviteTokenQuery)
    {
        _inviteTokenQuery = inviteTokenQuery;
    }

    public async Task<TokenInfoResponse> Handle(GetInfoByTokenQuery request, CancellationToken cancellationToken)
    {
        var inviteToken = await _inviteTokenQuery.GetValidTokenAsync(request.Token, cancellationToken);
        return new TokenInfoResponse { Email = inviteToken?.Email };
    }
}