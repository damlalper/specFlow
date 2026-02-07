namespace SpecFlowAI.Domain.Entities;

public class QAReport
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public Project Project { get; set; } = null!;
}
