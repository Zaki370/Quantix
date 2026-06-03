namespace Application.Common.Interfaces.Repositories;

public interface IUserPermissionRepositoryQuery
{
    Task<List<string>> GetPermissionsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
