using SpecFlowAI.Application.Llm;

namespace SpecFlowAI.Infrastructure.Llm;

/// <summary>
/// Gerçek HTTP çağrısı yapmayan, geliştirme için basit stub LLM client.
/// </summary>
public class StubLlmClient : ILlmClient
{
    public Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var joined = string.Join(Environment.NewLine, request.Messages.Select(m => $"{m.Role}: {m.Content}"));

        var content = $"[STUB LLM RESPONSE - model={request.Model}]\n{joined}";

        return Task.FromResult(new LlmResponse(content));
    }
}

