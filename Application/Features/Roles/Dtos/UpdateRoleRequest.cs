namespace Application.Features.Roles.Dtos;

public class UpdateRoleRequest
{
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = new();
}
