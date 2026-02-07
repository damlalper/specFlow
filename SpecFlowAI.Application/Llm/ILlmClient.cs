namespace SpecFlowAI.Application.Llm;

public record LlmMessage(string Role, string Content);

public record LlmRequest(
    string Model,
    IReadOnlyList<LlmMessage> Messages,
    double Temperature = 0.2,
    int MaxTokens = 1024);

public record LlmResponse(string Content);

/// <summary>
/// OpenAI-compatible LLM istemcisi için soyutlama.
/// </summary>
public interface ILlmClient
{
    Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default);
}

