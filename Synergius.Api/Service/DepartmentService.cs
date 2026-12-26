using Synergius.Api.Dto.Organization.Department;

namespace Synergius.Api.Service;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentRead>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DepartmentRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DepartmentRead> CreateAsync(DepartmentCreate request, CancellationToken cancellationToken = default);
    Task<DepartmentRead?> UpdateAsync(Guid id, DepartmentUpdate request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
