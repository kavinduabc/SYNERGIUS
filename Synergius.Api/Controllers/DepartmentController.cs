using Microsoft.AspNetCore.Mvc;
using Synergius.Api.Dto.Organization.Department;
using Synergius.Api.Service;

namespace Synergius.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DepartmentController(IDepartmentService departmentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentRead>>> GetAll(CancellationToken cancellationToken)
        => Ok(await departmentService.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DepartmentRead>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var department = await departmentService.GetByIdAsync(id, cancellationToken);
        return department is null ? NotFound() : Ok(department);
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentRead>> Create(DepartmentCreate request, CancellationToken cancellationToken)
    {
        var department = await departmentService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DepartmentRead>> Update(Guid id, DepartmentUpdate request, CancellationToken cancellationToken)
    {
        var department = await departmentService.UpdateAsync(id, request, cancellationToken);
        return department is null ? NotFound() : Ok(department);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => await departmentService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
