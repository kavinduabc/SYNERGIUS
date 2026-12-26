using Microsoft.EntityFrameworkCore;
using Synergius.Api.Dto.Organization.Team;
using Synergius.Api.Mapper.Organization;
using Synergius.Api.Model;

namespace Synergius.Api.Service.ServiceImpl;

public sealed class TeamServiceI(AppDbContext dbContext) : ITeamService
{
    public async Task<IReadOnlyList<TeamRead>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var teams = await dbContext.Teams.AsNoTracking()
            .Where(team => !team.IsDeleted)
            .OrderBy(team => team.Name)
            .ToListAsync(cancellationToken);
        return teams.Select(team => team.ToTeamRead()).ToList();
    }

    public async Task<TeamRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await dbContext.Teams.AsNoTracking()
            .FirstOrDefaultAsync(team => team.Id == id && !team.IsDeleted, cancellationToken);
        return team?.ToTeamRead();
    }

    public async Task<TeamRead> CreateAsync(TeamCreate request, CancellationToken cancellationToken = default)
    {
        var team = request.ToTeam();
        team.CreatedAt = DateTime.UtcNow;
        dbContext.Teams.Add(team);
        await dbContext.SaveChangesAsync(cancellationToken);
        return team.ToTeamRead();
    }

    public async Task<TeamRead?> UpdateAsync(Guid id, TeamUpdate request, CancellationToken cancellationToken = default)
    {
        var team = await dbContext.Teams
            .FirstOrDefaultAsync(team => team.Id == id && !team.IsDeleted, cancellationToken);
        if (team is null) return null;

        team.DepartmentId = request.DepartmentId;
        team.LeadEmployeeId = request.LeadEmployeeId;
        team.Name = request.Name;
        team.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return team.ToTeamRead();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await dbContext.Teams
            .FirstOrDefaultAsync(team => team.Id == id && !team.IsDeleted, cancellationToken);
        if (team is null) return false;

        team.IsDeleted = true;
        team.IsActive = false;
        team.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
