using System.ComponentModel.DataAnnotations;

namespace Synergius.Api.Dto.IdentityAndAccess.Role;

public class RoleUpdate
{
    [Required, MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }
}
