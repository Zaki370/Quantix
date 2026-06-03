using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Size.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Size.Queries.GetSizeById;

public class GetSizeByIdQueryHandler
    : IRequestHandler<GetSizeByIdQuery, SizeResponseDto>
{
    private readonly ISizeRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetSizeByIdQueryHandler(
        ISizeRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<SizeResponseDto> Handle(
        GetSizeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var size = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.SIZE_NOT_FOUND);

        return _mapper.Map<SizeResponseDto>(size, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
