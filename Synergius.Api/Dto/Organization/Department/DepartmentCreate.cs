namespace Synergius.Api.Dto.Organization.Department;

public class DepartmentCreate
{
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public Guid ParentDepartmentId { get; set; }
    public Guid ManagerEmployeeId { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
}
