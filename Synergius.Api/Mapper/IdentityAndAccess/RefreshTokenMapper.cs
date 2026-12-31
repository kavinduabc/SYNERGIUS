using Synergius.Api.Dto.IdentityAndAccess.RefreshToken;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Mapper.IdentityAndAccess;

public static class RefreshTokenMapper
{
    public static RefreshTokenRead ToRefreshTokenRead(this RefreshToken token) => new()
    {
        Id = token.Id,
        UserId = token.UserId,
        ExpiresAt = token.ExpiresAt,
        RevokedAt = token.RevokedAt,
        CreatedByIp = token.CreatedByIp
    };
}
