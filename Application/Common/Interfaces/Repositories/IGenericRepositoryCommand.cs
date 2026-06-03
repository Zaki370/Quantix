namespace Application.Common.Interfaces.Repositories;

public interface IGenericRepositoryCommand<T> where T : class
{
    /// <summary>
    /// Fügt eine Entität hinzu
    /// </summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fügt mehrere Entitäten hinzu
    /// </summary>
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Aktualisiert eine Entität
    /// </summary>
    void Update(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Aktualisiert mehrere Entitäten
    /// </summary>
    void UpdateRange(IEnumerable<T> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Löscht eine Entität
    /// </summary>
    void Delete(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Löscht eine Entität By Id
    /// </summary>
    Task<bool> DeleteByIdAsync(Guid Id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Löscht mehrere Entitäten
    /// </summary>
    void DeleteRange(IEnumerable<T> entities, CancellationToken cancellationToken = default);
}