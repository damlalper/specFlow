using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Domain.Entities;

namespace SpecFlowAI.Application.Mappings;

public static class MappingExtensions
{
    // Project
    public static ProjectDto ToDto(this Project entity) =>
        new(entity.Id, entity.Name, entity.Description, entity.Status.ToString(), entity.CreatedAt, entity.UpdatedAt);

    // Epic
    public static EpicDto ToDto(this Epic entity) =>
        new(entity.Id, entity.ProjectId, entity.Title, entity.Description);

    // Story
    public static StoryDto ToDto(this Story entity) =>
        new(entity.Id, entity.EpicId, entity.Title, entity.Description);

    // AcceptanceCriteria
    public static AcceptanceCriteriaDto ToDto(this AcceptanceCriteria entity) =>
        new(entity.Id, entity.StoryId, entity.Description, entity.IsSatisfied);

    // Prd
    public static PrdDto ToDto(this Prd entity) =>
        new(entity.Id, entity.ProjectId, entity.Title, entity.Content, entity.CreatedAt, entity.UpdatedAt);

    // AgentOutput
    public static AgentOutputDto ToDto(this AgentOutput entity) =>
        new(entity.Id, entity.ProjectId, entity.AgentType, entity.Payload, entity.CreatedAt);

    // DecisionLog
    public static DecisionLogDto ToDto(this DecisionLog entity) =>
        new(entity.Id, entity.ProjectId, entity.Title, entity.Description, entity.MadeBy, entity.CreatedAt);

    // QAReport
    public static QaReportDto ToDto(this QAReport entity) =>
        new(entity.Id, entity.ProjectId, entity.Summary, entity.Details, entity.CreatedAt);
}
