namespace SpecFlowAI.Application.Services;

using SpecFlowAI.Domain.Entities;

public record QaGenerationRequest(Guid ProjectId);

public record QaGenerationResult(
    IEnumerable<string> UnitTests,
    IEnumerable<string> IntegrationTests,
    IEnumerable<string> ApiTests,
    IEnumerable<string> EdgeCases,
    QAReport? Report);

public interface IQaService
{
    Task<QaGenerationResult> GenerateQaAsync(QaGenerationRequest request, CancellationToken cancellationToken = default);
}

