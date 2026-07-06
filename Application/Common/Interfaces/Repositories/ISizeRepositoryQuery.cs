using Domain.Entities.Classification;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Size (Lesen)
/// </summary>
public interface ISizeRepositoryQuery : IGenericRepositoryQuery<Size>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}