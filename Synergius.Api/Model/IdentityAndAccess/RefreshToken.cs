using System.ComponentModel.DataAnnotations;

namespace Synergius.Api.Model.IdentityAndAccess;

public class RefreshToken
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid UserId { get; set; }

    [Required, MaxLength(512)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    [MaxLength(64)]
    public string? CreatedByIp { get; set; }

    public User User { get; set; } = null!;
}
