namespace Synergius.Api.Dto.Organization.Branch;

public class BranchUpdate
{
    public Guid CompanyId { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public bool IsActive { get; set; } = true;
}
