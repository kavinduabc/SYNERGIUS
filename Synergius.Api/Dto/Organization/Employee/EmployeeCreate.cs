namespace Synergius.Api.Dto.Organization.Employee;

public class EmployeeCreate
{
    public Guid CompanyId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid BranchId { get; set; }
    public Guid TeamId { get; set; }
    public Guid ManagerId { get; set; }
    public Guid UserId { get; set; }
    public required string EmployeeNo { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string JobTitle { get; set; }
    public required string Phone { get; set; }
    public DateOnly HireDate { get; set; }
}
