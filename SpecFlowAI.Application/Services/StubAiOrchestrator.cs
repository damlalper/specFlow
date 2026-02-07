using SpecFlowAI.Domain.Entities;

namespace SpecFlowAI.Application.Services;

/// <summary>
/// Geçici AI orchestrator implementasyonu.
/// Gerçek LLM entegrasyonu yerine PRD’de tarif edilen pipeline’ın iskeletini kurar.
/// </summary>
public class StubAiOrchestrator : IAiOrchestrator
{
    public Task<SpecGenerationResult> GenerateSpecAsync(IdeaInput input, CancellationToken cancellationToken = default)
    {
        // Future: Burada Product Manager, Tech Lead, QA, Risk ve Refiner agent’larını çağıracağız.
        var prd = $"Auto-generated PRD for idea: {input.Idea}";

        var epics = new[]
        {
            "Epic: Capture product requirements",
            "Epic: Implement core backend services",
            "Epic: Automated QA and metrics"
        };

        var stories = new[]
        {
            "Story: As a user, I can create a project with an idea",
            "Story: As a user, I can view generated PRD and specs"
        };

        var acceptanceCriteria = new[]
        {
            "AC: Project must have name, description, and status",
            "AC: PRD must be versioned and traceable to the idea"
        };

        var technicalDesignDraft = "High-level architecture: .NET 8 Web API + AI orchestrator + EF Core + SQL Server.";

        var result = new SpecGenerationResult(
            prd,
            epics,
            stories,
            acceptanceCriteria,
            technicalDesignDraft);

        return Task.FromResult(result);
    }
}

