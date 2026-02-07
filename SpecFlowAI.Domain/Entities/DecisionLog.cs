namespace SpecFlowAI.Domain.Entities;

public class DecisionLog
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string MadeBy { get; set; } = "System";
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public Project Project { get; set; } = null!;
}
