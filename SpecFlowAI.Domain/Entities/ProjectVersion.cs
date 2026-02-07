namespace SpecFlowAI.Domain.Entities;

public class ProjectVersion
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string VersionNumber { get; set; } = "v1";
    public string? Summary { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public Project Project { get; set; } = null!;
}
