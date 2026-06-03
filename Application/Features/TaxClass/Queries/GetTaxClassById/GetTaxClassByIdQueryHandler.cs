using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Application.Features.TaxClass.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Queries.GetTaxClassById;

public class GetTaxClassByIdQueryHandler
    : IRequestHandler<GetTaxClassByIdQuery, TaxClassResponseDto>
{
    private readonly ITaxClassRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetTaxClassByIdQueryHandler(
        ITaxClassRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<TaxClassResponseDto> Handle(
        GetTaxClassByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.TAX_CLASS_NOT_FOUND,
                $"Steuerklasse mit ID '{request.Id}' wurde nicht gefunden.");

        return _mapper.Map<TaxClassResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
