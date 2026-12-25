namespace Synergius.Api.Dto.Organization.Team;

public class TeamCreate
{
    public Guid DepartmentId { get; set; }
    public Guid LeadEmployeeId { get; set; }
    public required string Name { get; set; }
}
