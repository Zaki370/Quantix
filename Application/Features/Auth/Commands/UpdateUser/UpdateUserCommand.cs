using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.UpdateUser;

public class UpdateUserCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
    public Guid CurrentUserId { get; set; }  // ← NEU: Wer führt die Aktion aus?
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
}