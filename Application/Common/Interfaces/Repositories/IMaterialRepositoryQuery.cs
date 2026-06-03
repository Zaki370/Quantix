using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Material (Lesen)
/// </summary>
public interface IMaterialRepositoryQuery : IGenericRepositoryQuery<Material>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}