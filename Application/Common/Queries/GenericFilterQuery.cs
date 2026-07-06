using Application.Common.Models;
using MediatR;

namespace Application.Common.Queries;

/// <summary>
/// DTO-Mapping variant – gibt PagedResult&lt;TDto&gt; zurück.
/// </summary>
public class GenericFilterQuery<TEntity, TDto> : IRequest<PagedResult<TDto>>
    where TEntity : class
    where TDto    : class
{
    public QueryParams Params { get; set; } = new();
}
