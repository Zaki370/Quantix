using Domain.Entities.Classification;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Color (Lesen)
/// </summary>
public interface IColorRepositoryQuery : ITranslationRepositoryQuery<Color, ColorTranslation>
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}