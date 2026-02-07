namespace SpecFlowAI.Application.Services;

/// <summary>
/// Geçici metrics servisi.
/// Gerçek hesaplama Infrastructure katmanındaki implementasyona devredilebilir.
/// </summary>
public class StubMetricsService : IMetricsService
{
    public async Task<MetricsResult> CalculateAsync(Guid ProjectId, CancellationToken cancellationToken = default)
    {
        var result = new MetricsResult(
            SpecCompleteness: 0.75,
            StoryClarity: 0.8,
            TestCoverage: 0.6,
            RiskScore: 0.3,
            DeliveryReadiness: 0.55,
            AiOutputQuality: 0.7);

        return result;
    }
}

