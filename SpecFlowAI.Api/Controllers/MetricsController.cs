using Microsoft.AspNetCore.Mvc;
using SpecFlowAI.Application.Services;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetricsController : ControllerBase
{
    private readonly IMetricsService _metricsService;

    public MetricsController(IMetricsService metricsService)
    {
        _metricsService = metricsService;
    }

    [HttpGet("{projectId:guid}")]
    public async Task<ActionResult<MetricsResult>> Get(Guid projectId, CancellationToken cancellationToken)
    {
        var result = await _metricsService.CalculateAsync(projectId, cancellationToken);
        return Ok(result);
    }
}

