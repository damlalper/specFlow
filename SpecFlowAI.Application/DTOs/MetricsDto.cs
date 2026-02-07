namespace SpecFlowAI.Application.DTOs;

public record MetricsDto(
    double SpecCompleteness,
    double StoryClarity,
    double TestCoverage,
    double RiskScore,
    double DeliveryReadiness,
    double AiOutputQuality);
