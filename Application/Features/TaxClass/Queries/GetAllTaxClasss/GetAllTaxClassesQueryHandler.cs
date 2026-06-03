using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Application.Features.TaxClass.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.TaxClass.Queries.GetAllTaxClasss;

public class GetAllTaxClassesQueryHandler
    : IRequestHandler<GetAllTaxClassesQuery, IEnumerable<TaxClassResponseDto>>
{
    private readonly ITaxClassRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllTaxClassesQueryHandler(
        ITaxClassRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TaxClassResponseDto>> Handle(
        GetAllTaxClassesQuery request,
        CancellationToken cancellationToken)
    {
        var entities = await _query.GetAllAsync(cancellationToken);

        return entities.Select(entity =>
            _mapper.Map<TaxClassResponseDto>(entity, opt =>
            {
                opt.Items["lang"] = request.Language;
            })
        );
    }
}
