namespace SpecFlowAI.Application.Services;

public record MetricsResult(
    double SpecCompleteness,
    double StoryClarity,
    double TestCoverage,
    double RiskScore,
    double DeliveryReadiness,
    double AiOutputQuality);

public interface IMetricsService
{
    Task<MetricsResult> CalculateAsync(Guid ProjectId, CancellationToken cancellationToken = default);
}

