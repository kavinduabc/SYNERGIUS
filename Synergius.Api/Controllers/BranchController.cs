using Microsoft.AspNetCore.Mvc;
using Synergius.Api.Dto.Organization.Branch;
using Synergius.Api.Service;

namespace Synergius.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BranchController(IBranchService branchService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BranchRead>>> GetAll(CancellationToken cancellationToken)
        => Ok(await branchService.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BranchRead>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var branch = await branchService.GetByIdAsync(id, cancellationToken);
        return branch is null ? NotFound() : Ok(branch);
    }

    [HttpPost]
    public async Task<ActionResult<BranchRead>> Create(BranchCreate request, CancellationToken cancellationToken)
    {
        var branch = await branchService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = branch.Id }, branch);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BranchRead>> Update(Guid id, BranchUpdate request, CancellationToken cancellationToken)
    {
        var branch = await branchService.UpdateAsync(id, request, cancellationToken);
        return branch is null ? NotFound() : Ok(branch);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => await branchService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
