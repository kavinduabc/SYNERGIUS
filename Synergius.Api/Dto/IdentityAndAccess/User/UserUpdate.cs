using System.ComponentModel.DataAnnotations;

namespace Synergius.Api.Dto.IdentityAndAccess.User;

public class UserUpdate
{
    [Required, MaxLength(100)]
    public required string UserName { get; set; }

    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; set; }

    public bool TwoFactorEnabled { get; set; }
    public bool IsActive { get; set; }
}
