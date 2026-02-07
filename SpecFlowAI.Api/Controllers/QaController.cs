using Microsoft.AspNetCore.Mvc;
using SpecFlowAI.Application.Services;
using SpecFlowAI.Infrastructure;

namespace SpecFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QaController : ControllerBase
{
    private readonly IQaService _qaService;
    private readonly SpecFlowAIDbContext _dbContext;

    public QaController(IQaService qaService, SpecFlowAIDbContext dbContext)
    {
        _qaService = qaService;
        _dbContext = dbContext;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<QaGenerationResult>> Generate([FromBody] QaGenerationRequest request, CancellationToken cancellationToken)
    {
        var result = await _qaService.GenerateQaAsync(request, cancellationToken);

        if (result.Report is not null)
        {
            _dbContext.QAReports.Add(result.Report);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Ok(result);
    }
}

