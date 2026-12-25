using Synergius.Api.Dto.Organization.Company;

namespace Synergius.Api.Service;

public interface ICompanyService
{
    Task<IReadOnlyList<CompanyRead>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CompanyRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CompanyRead> CreateAsync(CompanyCreate request, CancellationToken cancellationToken = default);
    Task<CompanyRead?> UpdateAsync(Guid id, CompanyUpdate request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
