using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Application.Common.Interfaces.Repositories;
using Application.Common.Models;
using Infrastructure.Persistence.Context;
using Domain.Enums;

namespace Infrastructure.Persistence.Repositories;

public class GenericRepositoryQuery<T> : IGenericRepositoryQuery<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;
    protected IQueryable<T> Query => _dbSet.AsNoTracking();

    public GenericRepositoryQuery(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id, cancellationToken);
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Query.ToListAsync(cancellationToken);
    }

    public virtual async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await Query.Where(predicate).ToListAsync(cancellationToken);
    }

    public virtual async Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await Query.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public virtual async Task<bool> ExistsAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await Query.AnyAsync(predicate, cancellationToken);
    }

    public virtual async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await Query.CountAsync(cancellationToken);
    }

    public virtual async Task<int> CountAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await Query.CountAsync(predicate, cancellationToken);
    }

    public Task<List<T>> GetAllAsync(Language language, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<T?> GetByIdAsync(Guid id, Language language, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public virtual async Task<PagedResult<T>> QueryAsync(QueryParams queryParams, CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = Query;

        if (!string.IsNullOrWhiteSpace(queryParams.FilterBy) && !string.IsNullOrWhiteSpace(queryParams.Filter))
        {
            var property = typeof(T).GetProperty(queryParams.FilterBy,
                System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            if (property != null)
            {
                query = query.AsEnumerable()
                    .Where(e =>
                    {
                        var value = property.GetValue(e);
                        return value != null && value.ToString()!
                            .Contains(queryParams.Filter, StringComparison.OrdinalIgnoreCase);
                    })
                    .AsQueryable();
            }
        }        

        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            var property = typeof(T).GetProperty(queryParams.SortBy,
                System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            if (property != null)
            {
                var isDescending = string.Equals(queryParams.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
                query = isDescending
                    ? query.AsEnumerable().OrderByDescending(e => property.GetValue(e)).AsQueryable()
                    : query.AsEnumerable().OrderBy(e => property.GetValue(e)).AsQueryable();
            }
        }        

        var totalItems = query.Count();

        var page = queryParams.Page < 1 ? 1 : queryParams.Page;
        var pageSize = queryParams.PageSize < 1 ? 20 : queryParams.PageSize;

        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return await Task.FromResult(new PagedResult<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        });
    }
}