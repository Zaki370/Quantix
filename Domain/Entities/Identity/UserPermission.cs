using Domain.Enums;

namespace Domain.Entities.Identity;

public class UserPermission
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Permission Permission { get; set; }
}
