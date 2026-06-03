using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Color (Lesen)
/// </summary>
public interface IColorRepositoryQuery : IGenericRepositoryQuery<Color>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}