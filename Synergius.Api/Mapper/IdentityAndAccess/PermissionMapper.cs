using Synergius.Api.Dto.IdentityAndAccess.Permission;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Mapper.IdentityAndAccess;

public static class PermissionMapper
{
    public static PermissionRead ToPermissionRead(this Permission permission) => new()
    {
        Id = permission.Id,
        Code = permission.Code,
        Module = permission.Module,
        Description = permission.Description
    };

    public static Permission ToPermission(this PermissionCreate create) => new()
    {
        Code = create.Code,
        Module = create.Module,
        Description = create.Description
    };

    public static Permission ToPermission(this PermissionUpdate update) => new()
    {
        Code = update.Code,
        Module = update.Module,
        Description = update.Description
    };
}
