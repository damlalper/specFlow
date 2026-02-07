using Microsoft.Extensions.Configuration;
using SpecFlowAI.Application.Llm;

namespace SpecFlowAI.Application.Agents;

public class ProductManagerAgent : IAgent
{
    private readonly ILlmClient _llmClient;
    private readonly IConfiguration _configuration;

    public string AgentType => "ProductManager";

    public ProductManagerAgent(ILlmClient llmClient, IConfiguration configuration)
    {
        _llmClient = llmClient;
        _configuration = configuration;
    }

    public async Task<AgentResult> ExecuteAsync(AgentContext context, CancellationToken cancellationToken = default)
    {
        var model = _configuration["Llm:Model"] ?? "gpt-4.1-mini";

        var systemPrompt = """
            You are a Senior Product Manager for the SpecFlow AI platform.
            Given a product idea, produce a comprehensive PRD (Product Requirements Document) in JSON:
            {
              "title": "PRD title",
              "overview": "Product overview paragraph",
              "targetAudience": "Who this is for",
              "goals": ["goal1", "goal2"],
              "epics": [
                { "title": "Epic title", "description": "Epic description" }
              ],
              "stories": [
                { "epicTitle": "Parent epic title", "title": "Story title", "description": "As a ... I want ... so that ..." }
              ],
              "acceptanceCriteria": [
                { "storyTitle": "Parent story title", "criteria": "Given/When/Then description" }
              ],
              "outOfScope": ["item1"],
              "risks": ["risk1"]
            }
            Return ONLY valid JSON, no markdown fences.
            """;

        var request = new LlmRequest(
            Model: model,
            Messages: new[]
            {
                new LlmMessage("system", systemPrompt),
                new LlmMessage("user", $"Product Idea:\n{context.Idea}")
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
