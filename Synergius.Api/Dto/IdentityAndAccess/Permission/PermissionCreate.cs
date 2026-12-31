using System.ComponentModel.DataAnnotations;

namespace Synergius.Api.Dto.IdentityAndAccess.Permission;

public class PermissionCreate
{
    [Required, MaxLength(150)]
    public required string Code { get; set; }

    [MaxLength(100)]
    public string? Module { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}
