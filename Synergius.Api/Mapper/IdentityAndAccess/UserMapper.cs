using Synergius.Api.Dto.IdentityAndAccess.User;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Mapper.IdentityAndAccess;

public static class UserMapper
{
    public static UserRead ToUserRead(this User user) => new()
    {
        Id = user.Id,
        CompanyId = user.CompanyId,
        UserName = user.UserName,
        Email = user.Email,
        TwoFactorEnabled = user.TwoFactorEnabled,
        AccessFailedCount = user.AccessFailedCount,
        LastLoginAt = user.LastLoginAt,
        CreatedAt = user.CreatedAt,
        CreatedBy = user.CreatedBy,
        UpdatedAt = user.UpdatedAt,
        UpdatedBy = user.UpdatedBy,
        IsActive = user.IsActive,
        IsDeleted = user.IsDeleted
    };

    // The caller must hash the supplied password before mapping it to the entity.
    public static User ToUser(this UserCreate create, string passwordHash) => new()
    {
        CompanyId = create.CompanyId,
        UserName = create.UserName,
        Email = create.Email,
        PasswordHash = passwordHash,
        TwoFactorEnabled = create.TwoFactorEnabled
    };

    // Update the tracked entity so identity, audit, and password fields are preserved.
    public static User ApplyUpdate(this UserUpdate update, User user)
    {
        user.UserName = update.UserName;
        user.Email = update.Email;
        user.TwoFactorEnabled = update.TwoFactorEnabled;
        user.IsActive = update.IsActive;
        return user;
    }
}
