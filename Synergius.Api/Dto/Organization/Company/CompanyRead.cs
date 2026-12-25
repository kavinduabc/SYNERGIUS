namespace Synergius.Api.Dto.Organization.Company;

public class CompanyRead
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string LegalName { get; set; }
    public required string RegistrationNo { get; set; }
    public required string BaseCurrency { get; set; }
    public required string TimeZone { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
}
