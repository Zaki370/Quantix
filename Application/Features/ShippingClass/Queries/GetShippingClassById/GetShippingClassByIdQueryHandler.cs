using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.ShippingClass.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ShippingClass.Queries.GetShippingClassById;

public class GetShippingClassByIdQueryHandler
    : IRequestHandler<GetShippingClassByIdQuery, ShippingClassResponseDto>
{
    private readonly IShippingClassRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetShippingClassByIdQueryHandler(
        IShippingClassRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<ShippingClassResponseDto> Handle(
        GetShippingClassByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.SHIPPING_CLASS_NOT_FOUND,
                $"Versandklasse mit ID '{request.Id}' wurde nicht gefunden.");

        return _mapper.Map<ShippingClassResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
