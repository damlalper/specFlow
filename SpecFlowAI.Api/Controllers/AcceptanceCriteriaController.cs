using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AcceptanceCriteriaController : ControllerBase
{
    private readonly SpecFlowAIDbContext _dbContext;

    public AcceptanceCriteriaController(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("by-story/{storyId:guid}")]
    public async Task<ActionResult<IEnumerable<AcceptanceCriteriaDto>>> GetByStory(
        Guid storyId,
        CancellationToken cancellationToken)
    {
        var items = await _dbContext.AcceptanceCriteria
            .Where(ac => ac.StoryId == storyId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(items.Select(ac => ac.ToDto()));
    }

    [HttpPost]
    public async Task<ActionResult<AcceptanceCriteriaDto>> Create(
        [FromBody] CreateAcceptanceCriteriaRequest request,
        CancellationToken cancellationToken)
    {
        var ac = new AcceptanceCriteria
        {
            Id = Guid.NewGuid(),
            StoryId = request.StoryId,
            Description = request.Description,
            IsSatisfied = false
        };

        _dbContext.AcceptanceCriteria.Add(ac);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Created($"/api/acceptancecriteria/{ac.Id}", ac.ToDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateAcceptanceCriteriaRequest request,
        CancellationToken cancellationToken)
    {
        var ac = await _dbContext.AcceptanceCriteria.FindAsync([id], cancellationToken);
        if (ac is null)
            return NotFound();

        ac.Description = request.Description;
        ac.IsSatisfied = request.IsSatisfied;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/toggle")]
    public async Task<ActionResult<AcceptanceCriteriaDto>> ToggleSatisfied(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ac = await _dbContext.AcceptanceCriteria.FindAsync([id], cancellationToken);
        if (ac is null)
            return NotFound();

        ac.IsSatisfied = !ac.IsSatisfied;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(ac.ToDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var ac = await _dbContext.AcceptanceCriteria.FindAsync([id], cancellationToken);
        if (ac is null)
            return NotFound();

        _dbContext.AcceptanceCriteria.Remove(ac);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
