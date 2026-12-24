

using Synergius.Api.Models;

namespace Synergius.Api.Model.Organization;

public class Branch : BaseEntity
{
    public Guid CompanyId { get; set;}
    public string Code {get; set;}
    public string Name {get; set;}
    public string Address {get; set;}
    public string City {get; set;}
    public string Country {get; set;}

}