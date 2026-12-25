using Microsoft.AspNetCore.Mvc;
using Synergius.Api.Dto.Organization.Company;
using Synergius.Api.Service;

namespace Synergius.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CompanyController(ICompanyService companyService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CompanyRead>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CompanyRead>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await companyService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CompanyRead), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyRead>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var company = await companyService.GetByIdAsync(id, cancellationToken);
        return company is null ? NotFound() : Ok(company);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CompanyRead), StatusCodes.Status201Created)]
    public async Task<ActionResult<CompanyRead>> Create(CompanyCreate request, CancellationToken cancellationToken)
    {
        var company = await companyService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(CompanyRead), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyRead>> Update(Guid id, CompanyUpdate request, CancellationToken cancellationToken)
    {
        var company = await companyService.UpdateAsync(id, request, cancellationToken);
        return company is null ? NotFound() : Ok(company);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await companyService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
