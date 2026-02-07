namespace SpecFlowAI.Application.DTOs;

public record EpicDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description);

public record CreateEpicRequest(
    Guid ProjectId,
    string Title,
    string? Description);

public record UpdateEpicRequest(
    string Title,
    string? Description);
