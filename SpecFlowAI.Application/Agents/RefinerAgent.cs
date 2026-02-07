using Microsoft.Extensions.Configuration;
using SpecFlowAI.Application.Llm;

namespace SpecFlowAI.Application.Agents;

public class RefinerAgent : IAgent
{
    private readonly ILlmClient _llmClient;
    private readonly IConfiguration _configuration;

    public string AgentType => "Refiner";

    public RefinerAgent(ILlmClient llmClient, IConfiguration configuration)
    {
        _llmClient = llmClient;
        _configuration = configuration;
    }

    public async Task<AgentResult> ExecuteAsync(AgentContext context, CancellationToken cancellationToken = default)
    {
        var model = _configuration["Llm:Model"] ?? "gpt-4.1-mini";

        var allOutputs = string.Join("\n\n", context.PreviousOutputs.Select(kv => $"[{kv.Key}]:\n{kv.Value}"));

        var systemPrompt = """
            You are a Spec Refiner for the SpecFlow AI platform.
            Review ALL previous agent outputs (PRD, Tech Design, QA, Risk) and produce a refined final spec in JSON:
            {
              "prd": "Final refined PRD summary",
              "epics": ["Epic 1 title", "Epic 2 title"],
              "stories": ["Story 1 title", "Story 2 title"],
              "acceptanceCriteria": ["AC 1", "AC 2"],
              "technicalDesignDraft": "Final technical design summary",
              "consistencyIssues": ["issue1 if any"],
              "improvements": ["improvement1"],
              "overallQuality": "High/Medium/Low",
              "readinessScore": 0.85
            }
            Ensure consistency across PRD, tech design, QA plan, and risk assessment.
            Return ONLY valid JSON, no markdown fences.
            """;

        var request = new LlmRequest(
            Model: model,
            Messages: new[]
            {
                new LlmMessage("system", systemPrompt),
                new LlmMessage("user", $"All agent outputs:\n{allOutputs}\n\nOriginal idea: {context.Idea}")
            },
            MaxTokens: 4096);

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
