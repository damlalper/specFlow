namespace SpecFlowAI.Application.Services;

public record IdeaInput(string Idea, Guid ProjectId);

public record SpecGenerationResult(
    string Prd,
    IEnumerable<string> Epics,
    IEnumerable<string> Stories,
    IEnumerable<string> AcceptanceCriteria,
    string TechnicalDesignDraft);

public interface IAiOrchestrator
{
    Task<SpecGenerationResult> GenerateSpecAsync(IdeaInput input, CancellationToken cancellationToken = default);
}

