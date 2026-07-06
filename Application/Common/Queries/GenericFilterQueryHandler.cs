using Application.Common.Interfaces.Repositories;
using Application.Common.Models;
using AutoMapper;
using MediatR;

namespace Application.Common.Queries;

public class GenericFilterQueryHandler<TEntity, TDto>
    : IRequestHandler<GenericFilterQuery<TEntity, TDto>, PagedResult<TDto>>
    where TEntity : class
    where TDto : class
{
    private readonly IGenericRepositoryQuery<TEntity> _repository;
    private readonly IMapper _mapper;

    public GenericFilterQueryHandler(
        IGenericRepositoryQuery<TEntity> repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<TDto>> Handle(
        GenericFilterQuery<TEntity, TDto> request,
        CancellationToken cancellationToken)
    {
        var paged = await _repository.QueryAsync(request.Params, cancellationToken);

        var dtoItems = _mapper.Map<List<TDto>>(paged.Items);

        return new PagedResult<TDto>
        {
            Items = dtoItems,
            Page = paged.Page,
            PageSize = paged.PageSize,
            TotalItems = paged.TotalItems
        };
    }
}