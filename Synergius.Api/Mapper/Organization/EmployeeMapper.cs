using Synergius.Api.Dto.Organization.Employee;
using Synergius.Api.Model.Organization;

namespace Synergius.Api.Mapper.Organization;

public static class EmployeeMapper
{
    public static EmployeeRead ToEmployeeRead(this Employee employee)
    {
        return new EmployeeRead
        {
            Id = employee.Id,
            CompanyId = employee.CompanyId,
            DepartmentId = employee.DepartmentId,
            BranchId = employee.BranchId,
            TeamId = employee.TeamId,
            ManagerId = employee.ManagerId,
            UserId = employee.UserId,
            EmployeeNo = employee.EmployeeNo,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            JobTitle = employee.JobTitle,
            Phone = employee.Phone,
            HireDate = DateOnly.FromDateTime(employee.HireDate),
            CreatedAt = employee.CreatedAt,
            CreatedBy = employee.CreatedBy,
            UpdatedAt = employee.UpdatedAt,
            UpdatedBy = employee.UpdatedBy,
            IsActive = employee.IsActive,
            IsDeleted = employee.IsDeleted,
        };
    }

    public static Employee ToEmployee(this EmployeeCreate employeeCreate)
    {
        return new Employee
        {
            CompanyId = employeeCreate.CompanyId,
            DepartmentId = employeeCreate.DepartmentId,
            BranchId = employeeCreate.BranchId,
            TeamId = employeeCreate.TeamId,
            ManagerId = employeeCreate.ManagerId,
            UserId = employeeCreate.UserId,
            EmployeeNo = employeeCreate.EmployeeNo,
            FirstName = employeeCreate.FirstName,
            LastName = employeeCreate.LastName,
            Email = employeeCreate.Email,
            JobTitle = employeeCreate.JobTitle,
            Phone = employeeCreate.Phone,
            HireDate = employeeCreate.HireDate.ToDateTime(TimeOnly.MinValue),
        };
    }

    public static Employee ToEmployee(this EmployeeUpdate employeeUpdate)
    {
        return new Employee
        {
            CompanyId = employeeUpdate.CompanyId,
            DepartmentId = employeeUpdate.DepartmentId,
            BranchId = employeeUpdate.BranchId,
            TeamId = employeeUpdate.TeamId,
            ManagerId = employeeUpdate.ManagerId,
            UserId = employeeUpdate.UserId,
            EmployeeNo = employeeUpdate.EmployeeNo,
            FirstName = employeeUpdate.FirstName,
            LastName = employeeUpdate.LastName,
            Email = employeeUpdate.Email,
            JobTitle = employeeUpdate.JobTitle,
            Phone = employeeUpdate.Phone,
            HireDate = employeeUpdate.HireDate.ToDateTime(TimeOnly.MinValue),
        };
    }
}
