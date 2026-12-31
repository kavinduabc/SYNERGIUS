namespace Synergius.Api.Dto.IdentityAndAccess.UserRole;

public class UserRoleRead
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public Guid? DepartmentId { get; set; }
    public DateTime AssignedAt { get; set; }
}
