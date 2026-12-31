using Synergius.Api.Dto.IdentityAndAccess.UserRole;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Mapper.IdentityAndAccess;

public static class UserRoleMapper
{
    public static UserRoleRead ToUserRoleRead(this UserRole userRole) => new()
    {
        UserId = userRole.UserId,
        RoleId = userRole.RoleId,
        DepartmentId = userRole.DepartmentId,
        AssignedAt = userRole.AssignedAt
    };

    public static UserRole ToUserRole(this UserRoleCreate create) => new()
    {
        UserId = create.UserId,
        RoleId = create.RoleId,
        DepartmentId = create.DepartmentId
    };
}
