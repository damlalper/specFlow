using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SpecFlowAI.Application.Llm;
using SpecFlowAI.Domain.Entities;

namespace SpecFlowAI.Application.Services;

public class LlmBasedQaService : IQaService
{
    private readonly ILlmClient _llmClient;
    private readonly IConfiguration _configuration;

    public LlmBasedQaService(ILlmClient llmClient, IConfiguration configuration)
    {
        _llmClient = llmClient;
        _configuration = configuration;
    }

    public async Task<QaGenerationResult> GenerateQaAsync(QaGenerationRequest request, CancellationToken cancellationToken = default)
    {
        var model = _configuration["Llm:Model"] ?? "gpt-4.1-mini";

        var systemPrompt = """
            You are a QA Engineer generating comprehensive test suites.
            Produce a test plan in JSON:
            {
              "unitTests": ["test name 1", "test name 2"],
              "integrationTests": ["test name 1", "test name 2"],
              "apiTests": ["GET /api/endpoint returns 200", "POST /api/endpoint validates input"],
              "edgeCases": ["empty input", "very long strings", "concurrent requests"],
              "summary": "QA summary"
            }
            Return ONLY valid JSON.
            """;

        var llmRequest = new LlmRequest(
            Model: model,
            Messages: new[]
            {
                new LlmMessage("system", systemPrompt),
                new LlmMessage("user", $"Generate QA tests for project: {request.ProjectId}")
            },
            MaxTokens: 2048);

        try
        {
            var response = await _llmClient.GenerateAsync(llmRequest, cancellationToken);
            var doc = JsonDocument.Parse(response.Content);
            var root = doc.RootElement;

            var unitTests = root.TryGetProperty("unitTests", out var ut)
                ? ut.EnumerateArray().Select(x => x.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            var integrationTests = root.TryGetProperty("integrationTests", out var it)
                ? it.EnumerateArray().Select(x => x.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            var apiTests = root.TryGetProperty("apiTests", out var at)
                ? at.EnumerateArray().Select(x => x.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            var edgeCases = root.TryGetProperty("edgeCases", out var ec)
                ? ec.EnumerateArray().Select(x => x.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            var summary = root.TryGetProperty("summary", out var sm) ? sm.GetString() ?? "" : "";

            var report = new QAReport
            {
                Id = Guid.NewGuid(),
                ProjectId = request.ProjectId,
                Summary = summary,
                Details = response.Content,
                CreatedAt = DateTime.UtcNow
            };

            return new QaGenerationResult(unitTests, integrationTests, apiTests, edgeCases, report);
        }
        catch
        {
            // Fallback stub response
            return new QaGenerationResult(
                new[] { "Should_Create_Project", "Should_Validate_Input" },
                new[] { "Should_Persist_To_Database" },
                new[] { "GET /api/projects returns 200" },
                new[] { "Empty input handling" },
                new QAReport
                {
                    Id = Guid.NewGuid(),
                    ProjectId = request.ProjectId,
                    Summary = "QA generation fallback - LLM response could not be parsed",
                    Details = "{}",
                    CreatedAt = DateTime.UtcNow
                });
        }
    }
}
