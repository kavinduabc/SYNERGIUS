


using Synergius.Api.Dto.Organization.Company;
using Synergius.Api.Model.Organization;

namespace Synergius.Api.Mapper.Organization;

public static class CompanyMapper
{
    public static CompanyRead ToCompanyRead(this Company company)
    {
        return new CompanyRead
        {
            Id = company.Id,
            Name = company.Name,
            LegalName = company.LegalName,
            RegistrationNo = company.RegistrationNo,
            BaseCurrency = company.BaseCurrency,
            TimeZone = company.TimeZone,
            IsActive = company.IsActive,
            IsDeleted = company.IsDeleted,
            CreatedAt = company.CreatedAt,
            CreatedBy = company.CreatedBy,
            UpdatedAt = company.UpdatedAt,
            UpdatedBy = company.UpdatedBy,
        };
    }

    public static Company ToCompany(this CompanyCreate companyCreate)
    {
        return new Company
        {
            Name = companyCreate.Name,
            LegalName = companyCreate.LegalName,
            RegistrationNo = companyCreate.RegistrationNo,
            BaseCurrency = companyCreate.BaseCurrency,
            TimeZone = companyCreate.TimeZone,
        };
    }

    public static Company ToCompany(this CompanyUpdate companyUpdate)
    {
        return new Company
        {
            Id = companyUpdate.Id,
            Name = companyUpdate.Name,
            LegalName = companyUpdate.LegalName,
            RegistrationNo = companyUpdate.RegistrationNo,
            BaseCurrency = companyUpdate.BaseCurrency,
            TimeZone = companyUpdate.TimeZone,
        };
    }
}
