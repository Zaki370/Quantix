using Application.Common.Interfaces.Repositories;
using Application.Features.Material.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Material.Queries.GetAllMaterials;

public class GetAllMaterialsQueryHandler
    : IRequestHandler<GetAllMaterialsQuery, List<MaterialResponseDto>>
{
    private readonly IMaterialRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllMaterialsQueryHandler(
        IMaterialRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<MaterialResponseDto>> Handle(
        GetAllMaterialsQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _query.GetAllAsync(cancellationToken);

        return list
            .Select(material =>
                _mapper.Map<MaterialResponseDto>(material, opt =>
                {
                    opt.Items["lang"] = request.Language;
                })
            )
            .ToList();
    }
}
