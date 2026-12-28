
using Synergius.Api.Models;
using Synergius.Api.Model.IdentityAndAccess;

namespace Synergius.Api.Model.Organization;

public class Department : BaseEntity
{
    public Guid CompanyId {get; set;}
    public Guid BranchId {get;set;}
    public Guid  ParentDepartmentId {get; set;}
    public Guid ManagerEmployeeId {get;set;}
    public string Code {get;set;}
    public string Name {get;set;}
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
