using Microsoft.EntityFrameworkCore;
using Synergius.Api.Dto.Organization.Department;
using Synergius.Api.Mapper.Organization;
using Synergius.Api.Model;

namespace Synergius.Api.Service.ServiceImpl;

public sealed class DepartmentServiceI(AppDbContext dbContext) : IDepartmentService
{
    public async Task<IReadOnlyList<DepartmentRead>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var departments = await dbContext.Departments.AsNoTracking()
            .Where(department => !department.IsDeleted)
            .OrderBy(department => department.Name)
            .ToListAsync(cancellationToken);
        return departments.Select(department => department.ToDepartmentRead()).ToList();
    }

    public async Task<DepartmentRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var department = await dbContext.Departments.AsNoTracking()
            .FirstOrDefaultAsync(department => department.Id == id && !department.IsDeleted, cancellationToken);
        return department?.ToDepartmentRead();
    }

    public async Task<DepartmentRead> CreateAsync(DepartmentCreate request, CancellationToken cancellationToken = default)
    {
        var department = request.ToDepartment();
        department.CreatedAt = DateTime.UtcNow;
        dbContext.Departments.Add(department);
        await dbContext.SaveChangesAsync(cancellationToken);
        return department.ToDepartmentRead();
    }

    public async Task<DepartmentRead?> UpdateAsync(Guid id, DepartmentUpdate request, CancellationToken cancellationToken = default)
    {
        var department = await dbContext.Departments
            .FirstOrDefaultAsync(department => department.Id == id && !department.IsDeleted, cancellationToken);
        if (department is null) return null;

        department.CompanyId = request.CompanyId;
        department.BranchId = request.BranchId;
        department.ParentDepartmentId = request.ParentDepartmentId;
        department.ManagerEmployeeId = request.ManagerEmployeeId;
        department.Code = request.Code;
        department.Name = request.Name;
        department.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return department.ToDepartmentRead();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var department = await dbContext.Departments
            .FirstOrDefaultAsync(department => department.Id == id && !department.IsDeleted, cancellationToken);
        if (department is null) return false;

        department.IsDeleted = true;
        department.IsActive = false;
        department.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
