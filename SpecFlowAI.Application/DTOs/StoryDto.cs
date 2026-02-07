namespace SpecFlowAI.Application.DTOs;

public record StoryDto(
    Guid Id,
    Guid EpicId,
    string Title,
    string? Description);

public record CreateStoryRequest(
    Guid EpicId,
    string Title,
    string? Description);

public record UpdateStoryRequest(
    string Title,
    string? Description);
