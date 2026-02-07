using SpecFlowAI.Domain.Enums;

namespace SpecFlowAI.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
    public Guid? UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public User? User { get; set; }
    public ICollection<ProjectVersion> Versions { get; set; } = new List<ProjectVersion>();
    public ICollection<Prd> Prds { get; set; } = new List<Prd>();
    public ICollection<Epic> Epics { get; set; } = new List<Epic>();
    public ICollection<AgentOutput> AgentOutputs { get; set; } = new List<AgentOutput>();
    public ICollection<QAReport> QAReports { get; set; } = new List<QAReport>();
    public ICollection<Metric> Metrics { get; set; } = new List<Metric>();
    public ICollection<DecisionLog> DecisionLogs { get; set; } = new List<DecisionLog>();
}
