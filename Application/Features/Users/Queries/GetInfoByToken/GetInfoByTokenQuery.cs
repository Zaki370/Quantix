using Application.Features.Users.Dtos;
using MediatR;

namespace Application.Features.Users.Queries.GetInfoByToken;

public class GetInfoByTokenQuery : IRequest<TokenInfoResponse>
{
    public string Token { get; set; }
    public GetInfoByTokenQuery(string token)
    {
        Token = token;
    }
}