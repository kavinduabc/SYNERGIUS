using System.ComponentModel.DataAnnotations;

namespace Synergius.Api.Model.IdentityAndAccess;

public class Role
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
