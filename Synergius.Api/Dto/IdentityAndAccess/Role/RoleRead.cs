namespace Synergius.Api.Dto.IdentityAndAccess.Role;

public class RoleRead
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
}
