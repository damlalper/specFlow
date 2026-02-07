namespace SpecFlowAI.Domain.Entities;

public class Story
{
    public Guid Id { get; set; }
    public Guid EpicId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Navigation properties
    public Epic Epic { get; set; } = null!;
    public ICollection<AcceptanceCriteria> AcceptanceCriteria { get; set; } = new List<AcceptanceCriteria>();
}
