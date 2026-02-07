namespace SpecFlowAI.Application.DTOs;

public record QaReportDto(
    Guid Id,
    Guid ProjectId,
    string Summary,
    string Details,
    DateTime CreatedAt);
