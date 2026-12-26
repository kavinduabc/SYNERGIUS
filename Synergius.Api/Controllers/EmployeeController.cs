using Microsoft.AspNetCore.Mvc;
using Synergius.Api.Dto.Organization.Employee;
using Synergius.Api.Service;

namespace Synergius.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EmployeeController(IEmployeeService employeeService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeRead>>> GetAll(CancellationToken cancellationToken)
        => Ok(await employeeService.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeeRead>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var employee = await employeeService.GetByIdAsync(id, cancellationToken);
        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeRead>> Create(EmployeeCreate request, CancellationToken cancellationToken)
    {
        var employee = await employeeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EmployeeRead>> Update(Guid id, EmployeeUpdate request, CancellationToken cancellationToken)
    {
        var employee = await employeeService.UpdateAsync(id, request, cancellationToken);
        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => await employeeService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
