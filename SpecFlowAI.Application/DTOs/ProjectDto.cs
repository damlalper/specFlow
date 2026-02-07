namespace SpecFlowAI.Application.DTOs;

public record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record CreateProjectRequest(
    string Name,
    string? Description);

public record UpdateProjectRequest(
    string Name,
    string? Description,
    string Status);
