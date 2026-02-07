using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Application.Services;
using SpecFlowAI.Domain.Entities;

namespace SpecFlowAI.Infrastructure.Services;

/// <summary>
/// Gerçek veriye dayalı olarak metrik hesaplayan servis.
/// PRD, Epics, Stories, QAReports ve DecisionLogs tablolarını kullanır.
/// </summary>
public class MetricsService : IMetricsService
{
    private readonly SpecFlowAIDbContext _dbContext;

    public MetricsService(SpecFlowAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MetricsResult> CalculateAsync(Guid ProjectId, CancellationToken cancellationToken = default)
    {
        var totalStories = await _dbContext.Stories
            .CountAsync(s => _dbContext.Epics.Any(e => e.Id == s.EpicId && e.ProjectId == ProjectId), cancellationToken);

        var totalAcceptanceCriteria = await _dbContext.AcceptanceCriteria
            .CountAsync(ac => _dbContext.Stories.Any(s => s.Id == ac.StoryId && _dbContext.Epics.Any(e => e.Id == s.EpicId && e.ProjectId == ProjectId)), cancellationToken);

        var satisfiedAcceptanceCriteria = await _dbContext.AcceptanceCriteria
            .CountAsync(ac =>
                ac.IsSatisfied &&
                _dbContext.Stories.Any(s => s.Id == ac.StoryId && _dbContext.Epics.Any(e => e.Id == s.EpicId && e.ProjectId == ProjectId)),
                cancellationToken);

        var qaReportsCount = await _dbContext.QAReports
            .CountAsync(r => r.ProjectId == ProjectId, cancellationToken);

        var decisionLogsCount = await _dbContext.DecisionLogs
            .CountAsync(d => d.ProjectId == ProjectId, cancellationToken);

        // Spec completeness: tatmin edilen acceptance criteria oranı
        double specCompleteness = totalAcceptanceCriteria == 0
            ? 0.0
            : (double)satisfiedAcceptanceCriteria / totalAcceptanceCriteria;

        // Story clarity: story sayısı varsa 0.7-1 arası, yoksa 0.3
        double storyClarity = totalStories == 0 ? 0.3 : 0.7 + Math.Min(totalStories, 10) / 50.0;

        // Test coverage: QA report sayısına göre kaba hesap (1 rapor = %40, 3+ rapor = %80)
        double testCoverage = qaReportsCount switch
        {
            0 => 0.1,
            1 => 0.4,
            2 => 0.6,
            _ => 0.8
        };

        // Risk score: specCompleteness ve testCoverage düşükse risk yüksek
        double riskScore = 1.0 - ((specCompleteness + testCoverage) / 2.0);

        // Delivery readiness: specCompleteness, testCoverage ve düşük risk’e bağlı ortalama skor
        double deliveryReadiness = (specCompleteness + testCoverage + (1.0 - riskScore)) / 3.0;

        // AI output quality: AgentOutput sayısı ve DecisionLog sayısına göre basit hesap
        var agentOutputsCount = await _dbContext.AgentOutputs
            .CountAsync(o => o.ProjectId == ProjectId, cancellationToken);

        double aiOutputQuality = agentOutputsCount == 0
            ? 0.3
            : 0.5 + Math.Min(agentOutputsCount + decisionLogsCount, 10) / 20.0;

        var result = new MetricsResult(
            SpecCompleteness: Math.Round(specCompleteness, 2),
            StoryClarity: Math.Round(storyClarity, 2),
            TestCoverage: Math.Round(testCoverage, 2),
            RiskScore: Math.Round(riskScore, 2),
            DeliveryReadiness: Math.Round(deliveryReadiness, 2),
            AiOutputQuality: Math.Round(aiOutputQuality, 2));

        var metricEntity = new Metric
        {
            Id = Guid.NewGuid(),
            ProjectId = ProjectId,
            SpecCompleteness = result.SpecCompleteness,
            StoryClarity = result.StoryClarity,
            TestCoverage = result.TestCoverage,
            RiskScore = result.RiskScore,
            DeliveryReadiness = result.DeliveryReadiness,
            AiOutputQuality = result.AiOutputQuality,
            CalculatedAt = DateTime.UtcNow
        };

        _dbContext.Metrics.Add(metricEntity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return result;
    }
}

