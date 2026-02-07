using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EpicsController : ControllerBase
{
    private readonly SpecFlowAIDbContext _dbContext;

    public EpicsController(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("by-project/{projectId:guid}")]
    public async Task<ActionResult<PagedResult<EpicDto>>> GetByProject(
        Guid projectId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Epics
            .Where(e => e.ProjectId == projectId)
            .AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new PagedResult<EpicDto>(
            items.Select(e => e.ToDto()).ToList(),
            totalCount, page, pageSize);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EpicDto>> GetEpic(Guid id, CancellationToken cancellationToken)
    {
        var epic = await _dbContext.Epics
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (epic is null)
            return NotFound();

        return Ok(epic.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<EpicDto>> CreateEpic(
        [FromBody] CreateEpicRequest request,
        CancellationToken cancellationToken)
    {
        var epic = new Epic
        {
            Id = Guid.NewGuid(),
            ProjectId = request.ProjectId,
            Title = request.Title,
            Description = request.Description
        };

        _dbContext.Epics.Add(epic);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetEpic), new { id = epic.Id }, epic.ToDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateEpic(
        Guid id,
        [FromBody] UpdateEpicRequest request,
        CancellationToken cancellationToken)
    {
        var epic = await _dbContext.Epics.FindAsync([id], cancellationToken);
        if (epic is null)
            return NotFound();

        epic.Title = request.Title;
        epic.Description = request.Description;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEpic(Guid id, CancellationToken cancellationToken)
    {
        var epic = await _dbContext.Epics.FindAsync([id], cancellationToken);
        if (epic is null)
            return NotFound();

        _dbContext.Epics.Remove(epic);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
