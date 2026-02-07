using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoriesController : ControllerBase
{
    private readonly SpecFlowAIDbContext _dbContext;

    public StoriesController(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("by-epic/{epicId:guid}")]
    public async Task<ActionResult<PagedResult<StoryDto>>> GetByEpic(
        Guid epicId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Stories
            .Where(s => s.EpicId == epicId)
            .AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new PagedResult<StoryDto>(
            items.Select(s => s.ToDto()).ToList(),
            totalCount, page, pageSize);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StoryDto>> GetStory(Guid id, CancellationToken cancellationToken)
    {
        var story = await _dbContext.Stories
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (story is null)
            return NotFound();

        return Ok(story.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<StoryDto>> CreateStory(
        [FromBody] CreateStoryRequest request,
        CancellationToken cancellationToken)
    {
        var story = new Story
        {
            Id = Guid.NewGuid(),
            EpicId = request.EpicId,
            Title = request.Title,
            Description = request.Description
        };

        _dbContext.Stories.Add(story);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetStory), new { id = story.Id }, story.ToDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStory(
        Guid id,
        [FromBody] UpdateStoryRequest request,
        CancellationToken cancellationToken)
    {
        var story = await _dbContext.Stories.FindAsync([id], cancellationToken);
        if (story is null)
            return NotFound();

        story.Title = request.Title;
        story.Description = request.Description;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteStory(Guid id, CancellationToken cancellationToken)
    {
        var story = await _dbContext.Stories.FindAsync([id], cancellationToken);
        if (story is null)
            return NotFound();

        _dbContext.Stories.Remove(story);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
