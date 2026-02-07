using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentOutputsController : ControllerBase
{
    private readonly SpecFlowAIDbContext _dbContext;

    public AgentOutputsController(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("by-project/{projectId:guid}")]
    public async Task<ActionResult<PagedResult<AgentOutputDto>>> GetByProject(
        Guid projectId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AgentOutputs
            .Where(a => a.ProjectId == projectId)
            .OrderByDescending(a => a.CreatedAt)
            .AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new PagedResult<AgentOutputDto>(
            items.Select(a => a.ToDto()).ToList(),
            totalCount, page, pageSize);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AgentOutputDto>> GetAgentOutput(
        Guid id,
        CancellationToken cancellationToken)
    {
        var output = await _dbContext.AgentOutputs
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (output is null)
            return NotFound();

        return Ok(output.ToDto());
    }
}
