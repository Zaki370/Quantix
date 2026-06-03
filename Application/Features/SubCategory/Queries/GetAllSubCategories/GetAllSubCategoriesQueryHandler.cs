using Application.Common.Interfaces.Repositories;
using Application.Features.SubCategory.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.SubCategory.Queries.GetAllSubCategories;

public class GetAllSubCategoriesQueryHandler
    : IRequestHandler<GetAllSubCategoriesQuery, List<SubCategoryResponseDto>>
{
    private readonly ISubCategoryRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllSubCategoriesQueryHandler(
        ISubCategoryRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<SubCategoryResponseDto>> Handle(
        GetAllSubCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _query.GetAllAsync(cancellationToken);

        return list
            .Select(entity =>
                _mapper.Map<SubCategoryResponseDto>(entity, opt =>
                {
                    opt.Items["lang"] = request.Language;
                })
            )
            .ToList();
    }
}
