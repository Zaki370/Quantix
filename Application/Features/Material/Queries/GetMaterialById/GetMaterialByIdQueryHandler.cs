using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Material.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Queries.GetMaterialById;

public class GetMaterialByIdQueryHandler
    : IRequestHandler<GetMaterialByIdQuery, MaterialResponseDto>
{
    private readonly IMaterialRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetMaterialByIdQueryHandler(
        IMaterialRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<MaterialResponseDto> Handle(
        GetMaterialByIdQuery request,
        CancellationToken cancellationToken)
    {
        var material = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.MATERIAL_NOT_FOUND);

        return _mapper.Map<MaterialResponseDto>(material, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
