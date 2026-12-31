using Synergius.Api.Dto.IdentityAndAccess.Role;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Mapper.IdentityAndAccess;

public static class RoleMapper
{
    public static RoleRead ToRoleRead(this Role role) => new()
    {
        Id = role.Id,
        Name = role.Name,
        Description = role.Description,
        IsSystemRole = role.IsSystemRole
    };

    public static Role ToRole(this RoleCreate create) => new()
    {
        Name = create.Name,
        Description = create.Description
    };

    public static Role ToRole(this RoleUpdate update) => new()
    {
        Name = update.Name,
        Description = update.Description,
        IsSystemRole = update.IsSystemRole
    };
}
