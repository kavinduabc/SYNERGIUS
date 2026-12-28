using Synergius.Api.Model.Organization;

namespace Synergius.Api.Model.IdentityAndAccess;

public class UserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public Guid? DepartmentId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public Department? Department { get; set; }
}
