using Microsoft.EntityFrameworkCore;
using Synergius.Api.Dto.Organization.Branch;
using Synergius.Api.Mapper.Organization;
using Synergius.Api.Model;

namespace Synergius.Api.Service.ServiceImpl;

public sealed class BranchServiceI(AppDbContext dbContext) : IBranchService
{
    public async Task<IReadOnlyList<BranchRead>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var branches = await dbContext.Branches.AsNoTracking()
            .Where(branch => !branch.IsDeleted)
            .OrderBy(branch => branch.Name)
            .ToListAsync(cancellationToken);

        return branches.Select(branch => branch.ToBranchRead()).ToList();
    }

    public async Task<BranchRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var branch = await dbContext.Branches.AsNoTracking()
            .FirstOrDefaultAsync(branch => branch.Id == id && !branch.IsDeleted, cancellationToken);

        return branch?.ToBranchRead();
    }

    public async Task<BranchRead> CreateAsync(BranchCreate request, CancellationToken cancellationToken = default)
    {
        var branch = request.ToBranch();
        branch.CreatedAt = DateTime.UtcNow;
        dbContext.Branches.Add(branch);
        await dbContext.SaveChangesAsync(cancellationToken);
        return branch.ToBranchRead();
    }

    public async Task<BranchRead?> UpdateAsync(Guid id, BranchUpdate request, CancellationToken cancellationToken = default)
    {
        var branch = await dbContext.Branches
            .FirstOrDefaultAsync(branch => branch.Id == id && !branch.IsDeleted, cancellationToken);

        if (branch is null)
        {
            return null;
        }

        branch.CompanyId = request.CompanyId;
        branch.Code = request.Code;
        branch.Name = request.Name;
        branch.Address = request.Address;
        branch.City = request.City;
        branch.Country = request.Country;
        branch.IsActive = request.IsActive;
        branch.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return branch.ToBranchRead();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var branch = await dbContext.Branches
            .FirstOrDefaultAsync(branch => branch.Id == id && !branch.IsDeleted, cancellationToken);

        if (branch is null)
        {
            return false;
        }

        branch.IsDeleted = true;
        branch.IsActive = false;
        branch.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
