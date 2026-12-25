namespace Synergius.Api.Dto.Organization.Team;

public class TeamRead
{
    public Guid Id { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid LeadEmployeeId { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
}
