using Synergius.Api.Dto.Organization.Employee;

namespace Synergius.Api.Service;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeRead>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EmployeeRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<EmployeeRead> CreateAsync(EmployeeCreate request, CancellationToken cancellationToken = default);
    Task<EmployeeRead?> UpdateAsync(Guid id, EmployeeUpdate request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
