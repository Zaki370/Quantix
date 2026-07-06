using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Users.Dtos;
using AutoMapper;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.CreateUserByAdmin;

public class CreateUserByAdminCommandHandler : IRequestHandler<CreateUserByAdminCommand, UserResponseDto>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordService _passwordService;

    public CreateUserByAdminCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordService passwordService)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _passwordService = passwordService;
    }

    public async Task<UserResponseDto> Handle(CreateUserByAdminCommand request, CancellationToken cancellationToken)
    {
        var emailUnique = await _userQuery.IsEmailUniqueAsync(request.Email, null, cancellationToken);
        if (!emailUnique)
            throw new ValidationException(ErrorCode.USER_EMAIL_EXISTS);

        var user = _mapper.Map<User>(request);
        user.PasswordHash = _passwordService.Hash(request.Password);

        await _userCommand.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserResponseDto>(user);
    }
}
