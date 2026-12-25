namespace Synergius.Api.Dto.Organization.Employee;

public class EmployeeRead
{
    public Guid Id { get; set; }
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
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
}
