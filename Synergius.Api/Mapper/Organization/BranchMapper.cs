

using Synergius.Api.Dto.Organization.Branch;
using Synergius.Api.Model.Organization;

namespace Synergius.Api.Mapper.Organization;


public static class BranchMapper
{
    public static BranchRead ToBranchRead(this Branch branch)
    {
        return new BranchRead
        {
            Id = branch.Id,
            CompanyId = branch.CompanyId,
            Code = branch.Code,
            Name = branch.Name,
            Address = branch.Address,
            City = branch.City,
            Country = branch.Country,
            CreatedAt = branch.CreatedAt,
            CreatedBy = branch.CreatedBy,
            UpdatedAt = branch.UpdatedAt,
            UpdatedBy = branch.UpdatedBy,
            IsActive = branch.IsActive,
            IsDeleted = branch.IsDeleted,
        };
    }

    public static Branch ToBranch(this BranchCreate branchCreate)
    {
        return new Branch
        {
            CompanyId = branchCreate.CompanyId,
            Code = branchCreate.Code,
            Name = branchCreate.Name,
            Address = branchCreate.Address,
            City = branchCreate.City,
            Country = branchCreate.Country,
        };
    }

    public static Branch ToBranch(this BranchUpdate branchUpdate)
    {
        return new Branch
        {
            CompanyId = branchUpdate.CompanyId,
            Code = branchUpdate.Code,
            Name = branchUpdate.Name,
            Address = branchUpdate.Address,
            City = branchUpdate.City,
            Country = branchUpdate.Country,
        };
    }
}
