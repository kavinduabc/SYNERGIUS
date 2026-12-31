namespace Synergius.Api.Dto.IdentityAndAccess.User;

public class UserRead
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public int AccessFailedCount { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
}
