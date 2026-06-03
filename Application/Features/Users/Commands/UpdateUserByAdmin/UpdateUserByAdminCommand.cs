using Application.Features.Users.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.UpdateUserByAdmin;

public sealed class UpdateUserByAdminCommand : IRequest<UserResponseDto>
{
    public Guid Id { get; set; }

    // Basisfelder
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    // Passwort-Reset (optional — nur setzen wenn != null)
    public string? NewPassword { get; set; }

    // MFA-Reset (optional — nur wenn Admin MFA deaktivieren will)
    public bool ResetMfa { get; set; } = false;
}
