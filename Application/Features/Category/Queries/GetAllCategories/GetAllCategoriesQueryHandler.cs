using Application.Common.Interfaces.Repositories;
using Application.Features.Category.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Category.Queries.GetAllCategories;

public class GetAllCategoriesQueryHandler
    : IRequestHandler<GetAllCategoriesQuery, IReadOnlyList<CategoryResponseDto>>
{
    private readonly ICategoryRepositoryQuery _repo;
    private readonly IMapper _mapper;

    public GetAllCategoriesQueryHandler(
        ICategoryRepositoryQuery repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CategoryResponseDto>> Handle(
        GetAllCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _repo.GetAllAsync(cancellationToken);

        return list
            .Select(category =>
                _mapper.Map<CategoryResponseDto>(category, opt =>
                {
                    opt.Items["lang"] = request.Language;
                }))
            .ToList();
    }
}
