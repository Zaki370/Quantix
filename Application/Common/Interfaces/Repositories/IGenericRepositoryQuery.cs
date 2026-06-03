using Application.Common.Models;
using Domain.Enums;
using System.Linq.Expressions;

namespace Application.Common.Interfaces.Repositories;

public interface IGenericRepositoryQuery<T> where T : class
{
    /// <summary>
    /// Holt eine Entität anhand der ID
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt alle Entitäten
    /// </summary>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt alle Entitäten (filter translation bei sprache)
    /// </summary>    
    Task<List<T>> GetAllAsync(Language language, CancellationToken ct);

    /// <summary>
    /// Holt eine Entität anhand der ID (filter translation bei sprache)
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, Language language, CancellationToken ct);

    /// <summary>
    /// Holt Entitäten mit Filter
    /// </summary>
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt eine Entität mit Filter
    /// </summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Prüft ob Entität existiert
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Zählt Entitäten
    /// </summary>
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Zählt Entitäten mit Filter
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt Entitäten mit Filtering, Sorting und Paging
    /// </summary>
    Task<PagedResult<T>> QueryAsync(QueryParams queryParams, CancellationToken cancellationToken = default);
}