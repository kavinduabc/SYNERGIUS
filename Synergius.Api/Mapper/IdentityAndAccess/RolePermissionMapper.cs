using Synergius.Api.Dto.IdentityAndAccess.RolePermission;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Mapper.IdentityAndAccess;

public static class RolePermissionMapper
{
    public static RolePermissionRead ToRolePermissionRead(this RolePermission rolePermission) => new()
    {
        RoleId = rolePermission.RoleId,
        PermissionId = rolePermission.PermissionId
    };

    public static RolePermission ToRolePermission(this RolePermissionCreate create) => new()
    {
        RoleId = create.RoleId,
        PermissionId = create.PermissionId
    };
}
