namespace SpecFlowAI.Application.DTOs;

public record DecisionLogDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string Description,
    string MadeBy,
    DateTime CreatedAt);
