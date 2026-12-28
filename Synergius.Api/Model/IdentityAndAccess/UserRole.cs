

namespace Synergius.Api.Model.IdentityAndAccess;

public class UserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId {get; set;}
    public Guid DepartmentId {get; set;}
    public DateTime AssignedAt {get; set;}
}