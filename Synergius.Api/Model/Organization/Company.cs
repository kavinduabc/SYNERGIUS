

using Synergius.Api.Models;

namespace Synergius.Api.Model.Organization;


public class Company : BaseEntity
{
    public string Name { get; set; }
    public string LegalName { get; set;}
    public string RegistrationNo {get; set;}
    public string BaseCurrency {get; set;}
    public string TimeZone {get; set;}
    
}