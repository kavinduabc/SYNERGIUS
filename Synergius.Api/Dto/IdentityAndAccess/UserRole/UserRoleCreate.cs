namespace Synergius.Api.Dto.IdentityAndAccess.UserRole;

public class UserRoleCreate
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public Guid? DepartmentId { get; set; }
}
