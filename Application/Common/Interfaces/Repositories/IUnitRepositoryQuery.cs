using Domain.Entities.Classification;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Unit (Lesen)
/// </summary>
public interface IUnitRepositoryQuery : IGenericRepositoryQuery<Unit>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}