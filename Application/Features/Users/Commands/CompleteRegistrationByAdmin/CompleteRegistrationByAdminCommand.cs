
using Application.Features.Users.Dtos;
using MediatR;

namespace Application.Features.Users.Commands.CompleteRegistrationByAdmin;

public class CompleteRegistrationByAdminCommand : IRequest<CompleteRegistrationResponse>
{
    public string Token { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}