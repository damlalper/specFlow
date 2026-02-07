namespace SpecFlowAI.Application.DTOs;

public record SpecGenerationRequestDto(
    Guid ProjectId,
    string Idea);

public record SpecGenerationResponseDto(
    string Prd,
    IEnumerable<string> Epics,
    IEnumerable<string> Stories,
    IEnumerable<string> AcceptanceCriteria,
    string TechnicalDesignDraft);
