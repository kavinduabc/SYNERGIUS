namespace Synergius.Api.Dto.IdentityAndAccess.Permission;

public class PermissionRead
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public string? Module { get; set; }
    public string? Description { get; set; }
}
