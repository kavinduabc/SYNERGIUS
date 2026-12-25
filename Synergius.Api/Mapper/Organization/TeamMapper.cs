using Synergius.Api.Dto.Organization.Team;
using Synergius.Api.Model.Organization;

namespace Synergius.Api.Mapper.Organization;

public static class TeamMapper
{
    public static TeamRead ToTeamRead(this Team team)
    {
        return new TeamRead
        {
            Id = team.Id,
            DepartmentId = team.DepartmentId,
            LeadEmployeeId = team.LeadEmployeeId,
            Name = team.Name,
            CreatedAt = team.CreatedAt,
            CreatedBy = team.CreatedBy,
            UpdatedAt = team.UpdatedAt,
            UpdatedBy = team.UpdatedBy,
            IsActive = team.IsActive,
            IsDeleted = team.IsDeleted,
        };
    }

    public static Team ToTeam(this TeamCreate teamCreate)
    {
        return new Team
        {
            DepartmentId = teamCreate.DepartmentId,
            LeadEmployeeId = teamCreate.LeadEmployeeId,
            Name = teamCreate.Name,
        };
    }

    public static Team ToTeam(this TeamUpdate teamUpdate)
    {
        return new Team
        {
            DepartmentId = teamUpdate.DepartmentId,
            LeadEmployeeId = teamUpdate.LeadEmployeeId,
            Name = teamUpdate.Name,
        };
    }
}
