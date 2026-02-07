using Microsoft.Extensions.Configuration;
using SpecFlowAI.Application.Llm;

namespace SpecFlowAI.Application.Agents;

public class RiskAgent : IAgent
{
    private readonly ILlmClient _llmClient;
    private readonly IConfiguration _configuration;

    public string AgentType => "Risk";

    public RiskAgent(ILlmClient llmClient, IConfiguration configuration)
    {
        _llmClient = llmClient;
        _configuration = configuration;
    }

    public async Task<AgentResult> ExecuteAsync(AgentContext context, CancellationToken cancellationToken = default)
    {
        var model = _configuration["Llm:Model"] ?? "gpt-4.1-mini";

        var allOutputs = string.Join("\n\n", context.PreviousOutputs.Select(kv => $"[{kv.Key}]:\n{kv.Value}"));

        var systemPrompt = """
            You are a Risk Analyst for the SpecFlow AI platform.
            Given the PRD, technical design, and QA plan, produce a risk assessment in JSON:
            {
              "risks": [
                {
                  "title": "Risk title",
                  "description": "Risk description",
                  "severity": "High/Medium/Low",
                  "probability": "High/Medium/Low",
                  "mitigation": "How to mitigate"
                }
              ],
              "overallRiskLevel": "High/Medium/Low",
              "recommendations": ["recommendation1", "recommendation2"],
              "summary": "Overall risk assessment summary"
            }
            Return ONLY valid JSON, no markdown fences.
            """;

        var request = new LlmRequest(
            Model: model,
            Messages: new[]
            {
                new LlmMessage("system", systemPrompt),
                new LlmMessage("user", $"All agent outputs so far:\n{allOutputs}")
            },
            MaxTokens: 2048);

        try
        {
            var response = await _llmClient.GenerateAsync(request, cancellationToken);
            return new AgentResult(AgentType, response.Content, true);
        }
        catch (Exception ex)
        {
            return new AgentResult(AgentType, string.Empty, false, ex.Message);
        }
    }
}
