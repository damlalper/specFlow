namespace SpecFlowAI.Domain.Entities;

public class AgentOutput
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string AgentType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public Project Project { get; set; } = null!;
}
