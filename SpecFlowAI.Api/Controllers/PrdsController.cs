using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrdsController : ControllerBase
{
    private readonly SpecFlowAIDbContext _dbContext;

    public PrdsController(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("by-project/{projectId:guid}")]
    public async Task<ActionResult<IEnumerable<PrdDto>>> GetByProject(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var items = await _dbContext.Prds
            .Where(p => p.ProjectId == projectId)
            .OrderByDescending(p => p.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(items.Select(p => p.ToDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PrdDto>> GetPrd(Guid id, CancellationToken cancellationToken)
    {
        var prd = await _dbContext.Prds
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (prd is null)
            return NotFound();

        return Ok(prd.ToDto());
    }
}
