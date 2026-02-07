namespace SpecFlowAI.Domain.Entities;

public class Epic
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Navigation properties
    public Project Project { get; set; } = null!;
    public ICollection<Story> Stories { get; set; } = new List<Story>();
}
