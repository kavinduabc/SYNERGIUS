

using Synergius.Api.Models;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Model.Organization;

public class Employee : BaseEntity
{
    public Guid CompanyId {get; set;}
    public Guid DepartmentId {get; set;}
    public Guid BranchId {get; set;}
    public Guid TeamId {get; set;}
    public Guid ManagerId {get; set;}
    public Guid UserId {get; set;}
    public string EmployeeNo {get; set;}
    public string FirstName {get; set;}
    public string LastName {get; set;}
    public string Email {get; set;}
    public string JobTitle {get; set;}
    public string Phone {get; set;}
    public DateTime HireDate {get; set;}
    public User? User { get; set; }
}
