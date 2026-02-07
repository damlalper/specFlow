using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QaReportsController : ControllerBase
{
    private readonly SpecFlowAIDbContext _dbContext;

    public QaReportsController(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("{projectId:guid}")]
    public async Task<ActionResult<PagedResult<QaReportDto>>> GetByProject(
        Guid projectId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.QAReports
            .Where(r => r.ProjectId == projectId)
            .OrderByDescending(r => r.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new PagedResult<QaReportDto>(
            items.Select(r => r.ToDto()).ToList(),
            totalCount, page, pageSize);

        return Ok(result);
    }
}
