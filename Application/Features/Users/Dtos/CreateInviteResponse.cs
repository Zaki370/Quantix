namespace Application.Features.Users.Dtos;

public class CreateInviteResponse
{
    public string Message { get; set; } = string.Empty;
    public string InviteLink { get; set; } = string.Empty;
}