using Application.Dtos;
using MediatR;

namespace Application.Features.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQuery : IRequest<CurrentUserDto>
{
}