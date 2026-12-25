using Microsoft.EntityFrameworkCore;
using Synergius.Api.Dto.Organization.Company;
using Synergius.Api.Mapper.Organization;
using Synergius.Api.Model;


namespace Synergius.Api.Service.ServiceImpl;

public  class CompanyServiceI(AppDbContext dbContext) : ICompanyService
{
    public async Task<IReadOnlyList<CompanyRead>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var companies = await dbContext.Companies
            .AsNoTracking()
            .Where(company => !company.IsDeleted)
            .OrderBy(company => company.Name)
            .ToListAsync(cancellationToken);

        return companies.Select(company => company.ToCompanyRead()).ToList();
    }

    public async Task<CompanyRead?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var company = await dbContext.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(company => company.Id == id && !company.IsDeleted, cancellationToken);

        return company?.ToCompanyRead();
    }

    public async Task<CompanyRead> CreateAsync(CompanyCreate request, CancellationToken cancellationToken = default)
    {
        var company = request.ToCompany();
        company.CreatedAt = DateTime.UtcNow;

        dbContext.Companies.Add(company);
        await dbContext.SaveChangesAsync(cancellationToken);

        return company.ToCompanyRead();
    }

    public async Task<CompanyRead?> UpdateAsync(Guid id, CompanyUpdate request, CancellationToken cancellationToken = default)
    {
        var company = await dbContext.Companies
            .FirstOrDefaultAsync(company => company.Id == id && !company.IsDeleted, cancellationToken);

        if (company is null)
        {
            return null;
        }

        company.Name = request.Name;
        company.LegalName = request.LegalName;
        company.RegistrationNo = request.RegistrationNo;
        company.BaseCurrency = request.BaseCurrency;
        company.TimeZone = request.TimeZone;
        company.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return company.ToCompanyRead();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var company = await dbContext.Companies
            .FirstOrDefaultAsync(company => company.Id == id && !company.IsDeleted, cancellationToken);

        if (company is null)
        {
            return false;
        }

        company.IsDeleted = true;
        company.IsActive = false;
        company.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
