namespace SpecFlowAI.Domain.Entities;

public class AcceptanceCriteria
{
    public Guid Id { get; set; }
    public Guid StoryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsSatisfied { get; set; }

    // Navigation property
    public Story Story { get; set; } = null!;
}
