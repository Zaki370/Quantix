using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using AutoMapper;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.Register;

public class RegisterHandler : IRequestHandler<RegisterCommand, RegisterResponse>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordService _passwordService;

    public RegisterHandler(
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

    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Prüfen ob Email bereits existiert
        var emailExists = await _userQuery.IsEmailUniqueAsync(request.Email, null, cancellationToken);
        if (!emailExists)
        {
            throw new Common.Exceptions.ValidationException(ErrorCode.EMAIL_ALREADY_IN_USE);
        }

        // Command → Entity mit Mapping
        var user = _mapper.Map<User>(request);
        user.PasswordHash = _passwordService.Hash(request.Password);

        await _userCommand.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisterResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Message = "Registrierung erfolgreich. Bitte bestätige deine Email."
        };
    }

    //private string HashPassword(string password)
    //{
    //    using var sha256 = SHA256.Create();
    //    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    //    return Convert.ToBase64String(hashedBytes);
    //}
}