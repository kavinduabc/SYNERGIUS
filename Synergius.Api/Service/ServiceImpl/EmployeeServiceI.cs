using Microsoft.EntityFrameworkCore;
using Synergius.Api.Dto.Organization.Employee;
using Synergius.Api.Mapper.Organization;
using Synergius.Api.Model;

namespace Synergius.Api.Service.ServiceImpl;

public sealed class EmployeeServiceI(AppDbContext dbContext) : IEmployeeService
{
    public async Task<IReadOnlyList<EmployeeRead>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var employees = await dbContext.Employees.AsNoTracking()
            .Where(employee => !employee.IsDeleted)
            .OrderBy(employee => employee.LastName).ThenBy(employee => employee.FirstName)
            .ToListAsync(cancellationToken);
        return employees.Select(employee => employee.ToEmployeeRead()).ToList();
    }

    public async Task<EmployeeRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await dbContext.Employees.AsNoTracking()
            .FirstOrDefaultAsync(employee => employee.Id == id && !employee.IsDeleted, cancellationToken);
        return employee?.ToEmployeeRead();
    }

    public async Task<EmployeeRead> CreateAsync(EmployeeCreate request, CancellationToken cancellationToken = default)
    {
        var employee = request.ToEmployee();
        employee.CreatedAt = DateTime.UtcNow;
        dbContext.Employees.Add(employee);
        await dbContext.SaveChangesAsync(cancellationToken);
        return employee.ToEmployeeRead();
    }

    public async Task<EmployeeRead?> UpdateAsync(Guid id, EmployeeUpdate request, CancellationToken cancellationToken = default)
    {
        var employee = await dbContext.Employees
            .FirstOrDefaultAsync(employee => employee.Id == id && !employee.IsDeleted, cancellationToken);
        if (employee is null) return null;

        employee.CompanyId = request.CompanyId;
        employee.DepartmentId = request.DepartmentId;
        employee.BranchId = request.BranchId;
        employee.TeamId = request.TeamId;
        employee.ManagerId = request.ManagerId;
        employee.UserId = request.UserId;
        employee.EmployeeNo = request.EmployeeNo;
        employee.FirstName = request.FirstName;
        employee.LastName = request.LastName;
        employee.Email = request.Email;
        employee.JobTitle = request.JobTitle;
        employee.Phone = request.Phone;
        employee.HireDate = request.HireDate.ToDateTime(TimeOnly.MinValue);
        employee.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return employee.ToEmployeeRead();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await dbContext.Employees
            .FirstOrDefaultAsync(employee => employee.Id == id && !employee.IsDeleted, cancellationToken);
        if (employee is null) return false;

        employee.IsDeleted = true;
        employee.IsActive = false;
        employee.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
