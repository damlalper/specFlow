namespace SpecFlowAI.Application.DTOs;

public record PrdDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string Content,
    DateTime CreatedAt,
    DateTime UpdatedAt);
