namespace SpecFlowAI.Application.Agents;

public record AgentContext(
    string Idea,
    Guid ProjectId,
    Dictionary<string, string> PreviousOutputs);

public record AgentResult(
    string AgentType,
    string Output,
    bool Success,
    string? Error = null);

public interface IAgent
{
    string AgentType { get; }
    Task<AgentResult> ExecuteAsync(AgentContext context, CancellationToken cancellationToken = default);
}
