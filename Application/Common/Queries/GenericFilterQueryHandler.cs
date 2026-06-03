using Application.Common.Interfaces.Repositories;
using Application.Common.Models;
using AutoMapper;
using MediatR;

namespace Application.Common.Queries;

/// <summary>
/// Gibt PagedResult&lt;TEntity&gt; zurück – kein Mapping.
/// </summary>
public class GenericFilterQueryHandler<TEntity>
    : IRequestHandler<GenericFilterQuery<TEntity>, PagedResult<TEntity>>
    where TEntity : class
{
    private readonly IGenericRepositoryQuery<TEntity> _repository;

    public GenericFilterQueryHandler(IGenericRepositoryQuery<TEntity> repository)
        => _repository = repository;

    public Task<PagedResult<TEntity>> Handle(
        GenericFilterQuery<TEntity> request,
        CancellationToken cancellationToken)
        => _repository.QueryAsync(request.Params, cancellationToken);
}

/// <summary>
/// Gibt PagedResult&lt;TDto&gt; zurück – mappt TEntity → TDto via AutoMapper.
/// </summary>
public class GenericFilterQueryHandler<TEntity, TDto>
    : IRequestHandler<GenericFilterQuery<TEntity, TDto>, PagedResult<TDto>>
    where TEntity : class
    where TDto    : class
{
    private readonly IGenericRepositoryQuery<TEntity> _repository;
    private readonly IMapper _mapper;

    public GenericFilterQueryHandler(
        IGenericRepositoryQuery<TEntity> repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }

    public async Task<PagedResult<TDto>> Handle(
        GenericFilterQuery<TEntity, TDto> request,
        CancellationToken cancellationToken)
    {
        var paged = await _repository.QueryAsync(request.Params, cancellationToken);

        return new PagedResult<TDto>
        {
            Items      = _mapper.Map<List<TDto>>(paged.Items),
            Page       = paged.Page,
            PageSize   = paged.PageSize,
            TotalItems = paged.TotalItems,
        };
    }
}
