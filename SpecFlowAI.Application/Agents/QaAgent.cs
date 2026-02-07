using Microsoft.Extensions.Configuration;
using SpecFlowAI.Application.Llm;

namespace SpecFlowAI.Application.Agents;

public class QaAgent : IAgent
{
    private readonly ILlmClient _llmClient;
    private readonly IConfiguration _configuration;

    public string AgentType => "QA";

    public QaAgent(ILlmClient llmClient, IConfiguration configuration)
    {
        _llmClient = llmClient;
        _configuration = configuration;
    }

    public async Task<AgentResult> ExecuteAsync(AgentContext context, CancellationToken cancellationToken = default)
    {
        var model = _configuration["Llm:Model"] ?? "gpt-4.1-mini";

        var prdOutput = context.PreviousOutputs.GetValueOrDefault("ProductManager", "");
        var techOutput = context.PreviousOutputs.GetValueOrDefault("TechLead", "");

        var systemPrompt = """
            You are a Senior QA Engineer for the SpecFlow AI platform.
            Given a PRD and technical design, produce a QA test plan in JSON:
            {
              "unitTests": [
                { "name": "TestName", "description": "What it tests", "type": "unit" }
              ],
              "integrationTests": [
                { "name": "TestName", "description": "What it tests", "type": "integration" }
              ],
              "apiTests": [
                { "name": "TestName", "endpoint": "GET /api/...", "expectedStatus": 200, "type": "api" }
              ],
              "edgeCases": [
                { "scenario": "Edge case description", "expectedBehavior": "What should happen" }
              ],
              "testCoverageGoal": "90%",
              "summary": "Overall QA strategy summary"
            }
            Return ONLY valid JSON, no markdown fences.
            """;

        var request = new LlmRequest(
            Model: model,
            Messages: new[]
            {
                new LlmMessage("system", systemPrompt),
                new LlmMessage("user", $"PRD:\n{prdOutput}\n\nTechnical Design:\n{techOutput}")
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
