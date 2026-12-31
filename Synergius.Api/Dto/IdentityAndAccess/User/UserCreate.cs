using System.ComponentModel.DataAnnotations;

namespace Synergius.Api.Dto.IdentityAndAccess.User;

public class UserCreate
{
    public Guid CompanyId { get; set; }

    [Required, MaxLength(100)]
    public required string UserName { get; set; }

    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; set; }

    [Required, MinLength(8), MaxLength(128)]
    public required string Password { get; set; }

    public bool TwoFactorEnabled { get; set; }
}
