using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DecisionLogsController : ControllerBase
{
    private readonly SpecFlowAIDbContext _dbContext;

    public DecisionLogsController(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("by-project/{projectId:guid}")]
    public async Task<ActionResult<PagedResult<DecisionLogDto>>> GetByProject(
        Guid projectId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.DecisionLogs
            .Where(d => d.ProjectId == projectId)
            .OrderByDescending(d => d.CreatedAt)
            .AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new PagedResult<DecisionLogDto>(
            items.Select(d => d.ToDto()).ToList(),
            totalCount, page, pageSize);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DecisionLogDto>> GetDecisionLog(
        Guid id,
        CancellationToken cancellationToken)
    {
        var log = await _dbContext.DecisionLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

        if (log is null)
            return NotFound();

        return Ok(log.ToDto());
    }
}
