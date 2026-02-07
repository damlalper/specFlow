using System.Text.Json;
using Microsoft.Extensions.Logging;
using SpecFlowAI.Application.Agents;

namespace SpecFlowAI.Application.Services;

public class AgentPipelineOrchestrator : IAiOrchestrator
{
    private readonly IEnumerable<IAgent> _agents;
    private readonly ILogger<AgentPipelineOrchestrator> _logger;

    public AgentPipelineOrchestrator(IEnumerable<IAgent> agents, ILogger<AgentPipelineOrchestrator> logger)
    {
        _agents = agents;
        _logger = logger;
    }

    public async Task<SpecGenerationResult> GenerateSpecAsync(IdeaInput input, CancellationToken cancellationToken = default)
    {
        var previousOutputs = new Dictionary<string, string>();

        // Execute agents in order: ProductManager → TechLead → QA → Risk → Refiner
        var agentOrder = new[] { "ProductManager", "TechLead", "QA", "Risk", "Refiner" };

        foreach (var agentType in agentOrder)
        {
            var agent = _agents.FirstOrDefault(a => a.AgentType == agentType);
            if (agent is null)
            {
                _logger.LogWarning("Agent {AgentType} not found, skipping.", agentType);
                continue;
            }

            var context = new AgentContext(input.Idea, input.ProjectId, previousOutputs);

            _logger.LogInformation("Executing agent: {AgentType}", agentType);
            var result = await agent.ExecuteAsync(context, cancellationToken);

            if (result.Success)
            {
                previousOutputs[agentType] = result.Output;
                _logger.LogInformation("Agent {AgentType} completed successfully.", agentType);
            }
            else
            {
                _logger.LogWarning("Agent {AgentType} failed: {Error}", agentType, result.Error);
                previousOutputs[agentType] = $"[FAILED: {result.Error}]";
            }
        }

        // Parse the Refiner output for the final spec
        return ParseFinalSpec(previousOutputs);
    }

    private static SpecGenerationResult ParseFinalSpec(Dictionary<string, string> outputs)
    {
        var refinerOutput = outputs.GetValueOrDefault("Refiner", "");

        try
        {
            var doc = JsonDocument.Parse(refinerOutput);
            var root = doc.RootElement;

            var prd = root.TryGetProperty("prd", out var prdEl) ? prdEl.GetString() ?? "" : "";
            var epics = root.TryGetProperty("epics", out var epicsEl)
                ? epicsEl.EnumerateArray().Select(x => x.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            var stories = root.TryGetProperty("stories", out var storiesEl)
                ? storiesEl.EnumerateArray().Select(x => x.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            var ac = root.TryGetProperty("acceptanceCriteria", out var acEl)
                ? acEl.EnumerateArray().Select(x => x.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            var tech = root.TryGetProperty("technicalDesignDraft", out var techEl) ? techEl.GetString() ?? "" : "";

            return new SpecGenerationResult(prd, epics, stories, ac, tech);
        }
        catch
        {
            // Fallback: use ProductManager output for PRD
            var pmOutput = outputs.GetValueOrDefault("ProductManager", "No PRD generated.");
            var techOutput = outputs.GetValueOrDefault("TechLead", "No technical design generated.");

            return new SpecGenerationResult(
                pmOutput,
                new[] { "Epic: Review AI-generated spec" },
                new[] { "Story: Validate PRD and extract user stories" },
                new[] { "AC: All agent outputs must be reviewed" },
                techOutput);
        }
    }
}
