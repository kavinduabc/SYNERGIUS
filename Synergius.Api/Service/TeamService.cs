using Synergius.Api.Dto.Organization.Team;

namespace Synergius.Api.Service;

public interface ITeamService
{
    Task<IReadOnlyList<TeamRead>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TeamRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TeamRead> CreateAsync(TeamCreate request, CancellationToken cancellationToken = default);
    Task<TeamRead?> UpdateAsync(Guid id, TeamUpdate request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
