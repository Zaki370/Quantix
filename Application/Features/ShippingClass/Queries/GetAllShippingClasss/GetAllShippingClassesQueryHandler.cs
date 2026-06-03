using Application.Common.Interfaces.Repositories;
using Application.Features.ShippingClass.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ShippingClass.Queries.GetAllShippingClasss;

public class GetAllShippingClassesQueryHandler
    : IRequestHandler<GetAllShippingClassesQuery, IEnumerable<ShippingClassResponseDto>>
{
    private readonly IShippingClassRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllShippingClassesQueryHandler(
        IShippingClassRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ShippingClassResponseDto>> Handle(
        GetAllShippingClassesQuery request,
        CancellationToken cancellationToken)
    {
        var entities = await _query.GetAllAsync(cancellationToken);

        return entities.Select(entity =>
            _mapper.Map<ShippingClassResponseDto>(entity, opt =>
            {
                opt.Items["lang"] = request.Language;
            })
        );
    }
}
