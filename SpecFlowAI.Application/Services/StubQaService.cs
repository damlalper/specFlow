using System.Text.Json;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Application.Services;

/// <summary>
/// Geçici QA generation servisi.
/// PRD’deki test türlerini (unit, integration, API, edge cases) temsil eder.
/// </summary>
public class StubQaService : IQaService
{
    public async Task<QaGenerationResult> GenerateQaAsync(QaGenerationRequest request, CancellationToken cancellationToken = default)
    {
        var unitTests = new[]
        {
            "Should_Create_Project_With_Valid_Data",
            "Should_Not_Create_Project_With_Invalid_Name"
        };

        var integrationTests = new[]
        {
            "Should_Persist_Project_In_Database",
            "Should_Generate_Spec_For_Project_Idea"
        };

        var apiTests = new[]
        {
            "GET /api/projects returns 200",
            "POST /api/spec/generate returns 200 with PRD content"
        };

        var edgeCases = new[]
        {
            "Empty idea text",
            "Very long descriptions",
            "Concurrent spec generation requests"
        };

        // QAReport kaydı oluştur
        var now = DateTime.UtcNow;
        var tempResult = new QaGenerationResult(unitTests, integrationTests, apiTests, edgeCases, null);
        var summary = $"QA suite generated for project {request.ProjectId} at {now:u}";

        var details = JsonSerializer.Serialize(tempResult);

        var report = new QAReport
        {
            Id = Guid.NewGuid(),
            ProjectId = request.ProjectId,
            Summary = summary,
            Details = details,
            CreatedAt = now
        };

        var result = new QaGenerationResult(unitTests, integrationTests, apiTests, edgeCases, report);

        return await Task.FromResult(result);
    }
}

