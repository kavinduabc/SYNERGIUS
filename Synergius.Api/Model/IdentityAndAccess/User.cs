


using System.ComponentModel.DataAnnotations;

namespace Syenergius.Api.Mapper.IdentityAndAccess;


public class User
{
    public Guid id { get; set; }
    public Guid CompanyId { get; set; }
    public String UserName { get; set; }
    [Required]
    [MaxLength(100)]
    public String Email { get; set; }

    [Required]
    [MaxLength(100)]
    public String Password {get ; set;}
    public bool IsActive { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public int AccessFailedCount { get; set; }
    public DateTime LastLoginAt { get; set;}
}