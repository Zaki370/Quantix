using MediatR;

namespace Application.Features.Users.Queries.GetUserPermissions;

public sealed record GetUserPermissionsQuery(Guid UserId) : IRequest<List<string>>;
