using Microsoft.AspNetCore.Mvc;
using Synergius.Api.Dto.Organization.Team;
using Synergius.Api.Service;

namespace Synergius.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TeamController(ITeamService teamService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TeamRead>>> GetAll(CancellationToken cancellationToken)
        => Ok(await teamService.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TeamRead>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var team = await teamService.GetByIdAsync(id, cancellationToken);
        return team is null ? NotFound() : Ok(team);
    }

    [HttpPost]
    public async Task<ActionResult<TeamRead>> Create(TeamCreate request, CancellationToken cancellationToken)
    {
        var team = await teamService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = team.Id }, team);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TeamRead>> Update(Guid id, TeamUpdate request, CancellationToken cancellationToken)
    {
        var team = await teamService.UpdateAsync(id, request, cancellationToken);
        return team is null ? NotFound() : Ok(team);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => await teamService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
