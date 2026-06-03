using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Users.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Queries.GetUserByIdByAdmin;

public class GetUserByIdByAdminQueryHandler : IRequestHandler<GetUserByIdByAdminQuery, UserResponseDto>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IMapper _mapper;

    public GetUserByIdByAdminQueryHandler(IUserRepositoryQuery userQuery, IMapper mapper)
    {
        _userQuery = userQuery;
        _mapper = mapper;
    }

    public async Task<UserResponseDto> Handle(GetUserByIdByAdminQuery request, CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

        return _mapper.Map<UserResponseDto>(user);
    }
}
