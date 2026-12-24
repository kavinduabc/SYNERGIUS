
using Synergius.Api.Models;

namespace Synergius.Api.Model.Organization;

public class Team : BaseEntity
{
    public Guid DepartmentId {get; set;}
    public Guid LeadEmployeeId {get; set;}
    public string Name {get; set;}
}