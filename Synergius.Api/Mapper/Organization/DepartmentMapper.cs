using Synergius.Api.Dto.Organization.Department;
using Synergius.Api.Model.Organization;

namespace Synergius.Api.Mapper.Organization;

public static class DepartmentMapper
{
    public static DepartmentRead ToDepartmentRead(this Department department)
    {
        return new DepartmentRead
        {
            Id = department.Id,
            CompanyId = department.CompanyId,
            BranchId = department.BranchId,
            ParentDepartmentId = department.ParentDepartmentId,
            ManagerEmployeeId = department.ManagerEmployeeId,
            Code = department.Code,
            Name = department.Name,
            CreatedAt = department.CreatedAt,
            CreatedBy = department.CreatedBy,
            UpdatedAt = department.UpdatedAt,
            UpdatedBy = department.UpdatedBy,
            IsActive = department.IsActive,
            IsDeleted = department.IsDeleted,
        };
    }

    public static Department ToDepartment(this DepartmentCreate departmentCreate)
    {
        return new Department
        {
            CompanyId = departmentCreate.CompanyId,
            BranchId = departmentCreate.BranchId,
            ParentDepartmentId = departmentCreate.ParentDepartmentId,
            ManagerEmployeeId = departmentCreate.ManagerEmployeeId,
            Code = departmentCreate.Code,
            Name = departmentCreate.Name,
        };
    }

    public static Department ToDepartment(this DepartmentUpdate departmentUpdate)
    {
        return new Department
        {
            CompanyId = departmentUpdate.CompanyId,
            BranchId = departmentUpdate.BranchId,
            ParentDepartmentId = departmentUpdate.ParentDepartmentId,
            ManagerEmployeeId = departmentUpdate.ManagerEmployeeId,
            Code = departmentUpdate.Code,
            Name = departmentUpdate.Name,
        };
    }
}
