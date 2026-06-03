using Application.Features.Users.Dtos;
using MediatR;

namespace Application.Features.Users.Queries.GetUserByIdByAdmin;

public sealed record GetUserByIdByAdminQuery(Guid Id) : IRequest<UserResponseDto>;
