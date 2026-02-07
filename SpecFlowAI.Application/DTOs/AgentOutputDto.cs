namespace SpecFlowAI.Application.DTOs;

public record AgentOutputDto(
    Guid Id,
    Guid ProjectId,
    string AgentType,
    string Payload,
    DateTime CreatedAt);
