namespace SpecFlowAI.Application.DTOs;

public record AcceptanceCriteriaDto(
    Guid Id,
    Guid StoryId,
    string Description,
    bool IsSatisfied);

public record CreateAcceptanceCriteriaRequest(
    Guid StoryId,
    string Description);

public record UpdateAcceptanceCriteriaRequest(
    string Description,
    bool IsSatisfied);
