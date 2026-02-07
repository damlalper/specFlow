namespace SpecFlowAI.Domain.Entities;

public class Metric
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public double SpecCompleteness { get; set; }
    public double StoryClarity { get; set; }
    public double TestCoverage { get; set; }
    public double RiskScore { get; set; }
    public double DeliveryReadiness { get; set; }
    public double AiOutputQuality { get; set; }
    public DateTime CalculatedAt { get; set; }

    // Navigation property
    public Project Project { get; set; } = null!;
}
