using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Color.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Queries.GetColorById;

public class GetColorByIdQueryHandler
    : IRequestHandler<GetColorByIdQuery, ColorResponseDto>
{
    private readonly IColorRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetColorByIdQueryHandler(
        IColorRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<ColorResponseDto> Handle(
        GetColorByIdQuery request,
        CancellationToken cancellationToken)
    {
        var color = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.COLOR_NOT_FOUND);

        return _mapper.Map<ColorResponseDto>(color, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
