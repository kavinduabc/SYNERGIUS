

using Synergius.Api.Dto.Organization.Branch;

namespace Synergius.Api.Service;



public interface IBranchService
{
    Task<IReadOnlyList<BranchRead>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BranchRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BranchRead> CreateAsync(BranchCreate request, CancellationToken cancellationToken = default);
    Task<BranchRead?> UpdateAsync(Guid id, BranchUpdate request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}