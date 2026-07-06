using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Admin.Commands.CreateFirstAdmin;

public class CompleteFirstAdminSetupHandler : IRequestHandler<CompleteFirstAdminSetupCommand, CompleteFirstAdminSetupResponse>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMfaService _mfaService;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenRepositoryCommand _refreshTokenCommand;
    private readonly IMapper _mapper;
    private readonly IPasswordService _passwordService;
    private readonly IUserRoleAssignmentRepositoryCommand _userRoleAssignmentCommand;

    public CompleteFirstAdminSetupHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IUnitOfWork unitOfWork,
        IMfaService mfaService,
        IJwtService jwtService,
        IRefreshTokenRepositoryCommand refreshTokenCommand,
        IMapper mapper,
        IPasswordService passwordService,
        IUserRoleAssignmentRepositoryCommand userRoleAssignmentCommand)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
        _mfaService = mfaService;
        _jwtService = jwtService;
        _refreshTokenCommand = refreshTokenCommand;
        _mapper = mapper;
        _passwordService = passwordService;
        _userRoleAssignmentCommand = userRoleAssignmentCommand;
    }

    public async Task<CompleteFirstAdminSetupResponse> Handle(CompleteFirstAdminSetupCommand request, CancellationToken cancellationToken)
    {
        // Prüfen ob bereits ein Admin existiert
        var hasAdmin = await _userQuery.HasAnyAdminAsync(cancellationToken);
        if (hasAdmin)
            throw new ValidationException(ErrorCode.ADMIN_ALREADY_EXISTS);

        // SetupKey validieren
        await ValidateSetupKeyAsync(request.SetupKey);

        // MFA Code validieren
        if (string.IsNullOrEmpty(request.TempSecretKey))
            throw new ValidationException(ErrorCode.TEMP_SECRET_KEY_MISSING);

        bool isValid = false;

        if (request.MfaMethod == MfaMethod.Authenticator)
        {
            isValid = _mfaService.VerifyCode(request.TempSecretKey, request.MfaCode);
        }
        else if (request.MfaMethod == MfaMethod.Email)
        {
            isValid = request.TempSecretKey == request.MfaCode;
        }

        if (!isValid)
            throw new ValidationException(ErrorCode.INVALID_MFA_CODE);

        // Prüfen ob Email bereits existiert
        var existingUser = await _userQuery.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
            throw new ValidationException(ErrorCode.EMAIL_ALREADY_IN_USE);

        // Passwort hashen
        var passwordHash = _passwordService.Hash(request.Password);

        // Admin erstellen
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            //PhoneNumber = request.PhoneNumber,
            Role = UserRole.Admin,
            IsActive = true,
            IsEmailConfirmed = true,
            IsMfaEnabled = true,
            CreatedAt = DateTime.UtcNow,
            MfaMethod = request.MfaMethod,
            MfaSecretKey = request.MfaMethod == MfaMethod.Authenticator ? request.TempSecretKey : null
        };

        await _userCommand.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Admin-Rolle zuweisen
        await _userRoleAssignmentCommand.AssignRoleAsync(user.Id, "Admin", cancellationToken);

        // Key-Datei löschen
        DeleteKeyFile();

        // Tokens generieren
        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = new RefreshToken
        {
            Token = _jwtService.GenerateRefreshToken(),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedByIp = "first-admin"
        };
        await _refreshTokenCommand.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CompleteFirstAdminSetupResponse
        {
            Success = true,
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            User = _mapper.Map<UserDto>(user),
            Message = "Admin erfolgreich erstellt"
        };
    }

    private async Task ValidateSetupKeyAsync(string setupKey)
    {
        var keyPath = GetKeyPath();

        if (!File.Exists(keyPath))
            throw new ValidationException(ErrorCode.SETUP_KEY_FILE_NOT_FOUND);

        var storedKey = (await File.ReadAllTextAsync(keyPath)).Trim();

        if (setupKey != storedKey)
            throw new ValidationException(ErrorCode.INVALID_SETUP_KEY);
    }

    private string GetKeyPath()
    {
        var rootPath = Directory.GetParent(Directory.GetCurrentDirectory())?.FullName;
        return Path.Combine(rootPath!, "first-admin-key.txt");
    }

    private void DeleteKeyFile()
    {
        var keyPath = GetKeyPath();
        try
        {
            if (File.Exists(keyPath))
                File.Delete(keyPath);
        }
        catch (IOException ex)
        {
            throw new ValidationException(ErrorCode.SETUP_KEY_FILE_OPEN);
        }
    }

    //private string HashPassword(string password)
    //{
    //    using var sha256 = SHA256.Create();
    //    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    //    return Convert.ToBase64String(hashedBytes);
    //}
}