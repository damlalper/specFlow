using Microsoft.Extensions.Configuration;
using SpecFlowAI.Application.Llm;

namespace SpecFlowAI.Application.Agents;

public class TechLeadAgent : IAgent
{
    private readonly ILlmClient _llmClient;
    private readonly IConfiguration _configuration;

    public string AgentType => "TechLead";

    public TechLeadAgent(ILlmClient llmClient, IConfiguration configuration)
    {
        _llmClient = llmClient;
        _configuration = configuration;
    }

    public async Task<AgentResult> ExecuteAsync(AgentContext context, CancellationToken cancellationToken = default)
    {
        var model = _configuration["Llm:Model"] ?? "gpt-4.1-mini";

        var prdOutput = context.PreviousOutputs.GetValueOrDefault("ProductManager", "No PRD available.");

        var systemPrompt = """
            You are a Senior Tech Lead for the SpecFlow AI platform.
            Given a PRD, produce a technical design document in JSON:
            {
              "architecture": "High-level architecture description",
              "techStack": ["technology1", "technology2"],
              "components": [
                { "name": "Component name", "responsibility": "What it does", "technology": "Tech used" }
              ],
              "dataModel": "Key entities and relationships description",
              "apiEndpoints": [
                { "method": "GET/POST", "path": "/api/...", "description": "What it does" }
              ],
              "securityConsiderations": ["consideration1"],
              "scalabilityNotes": "Scalability approach"
            }
            Return ONLY valid JSON, no markdown fences.
            """;

        var request = new LlmRequest(
            Model: model,
            Messages: new[]
            {
                new LlmMessage("system", systemPrompt),
                new LlmMessage("user", $"PRD Output:\n{prdOutput}")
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
