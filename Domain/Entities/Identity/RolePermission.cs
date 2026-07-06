using Domain.Enums;

namespace Domain.Entities.Identity;

public class RolePermission
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public Permission Permission { get; set; }
}
