using System.ComponentModel.DataAnnotations;

namespace Synergius.Api.Model.IdentityAndAccess;

public class Permission
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required, MaxLength(150)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Module { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
