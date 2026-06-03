using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Mappings;
using Application.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Queries.GetCurrentUser;

public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserRepositoryQuery _userRepository;
    private readonly IMapper _mapper;

    public GetCurrentUserHandler(
        ICurrentUserService currentUserService,
        IUserRepositoryQuery userRepository,
        IMapper mapper)
    {
        _currentUserService = currentUserService;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<CurrentUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            throw new UnauthorizedException(ErrorCode.USER_NOT_AUTHORIZED);
        }

        var user = await _userRepository.GetByIdAsync(userId.Value, cancellationToken);
        if (user == null)
        {
            throw new NotFoundException(ErrorCode.USER_NOT_FOUND, $"User nicht gefunden");
        }

        return _mapper.Map<CurrentUserDto>(user);

    }
}