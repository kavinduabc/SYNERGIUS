namespace Synergius.Api.Dto.Organization.Company;

public class CompanyCreate
{
    public required string Name { get; set; }
    public required string LegalName { get; set; }
    public required string RegistrationNo { get; set; }
    public required string BaseCurrency { get; set; }
    public required string TimeZone { get; set; }
}
