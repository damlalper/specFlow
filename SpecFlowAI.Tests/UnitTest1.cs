using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using SpecFlowAI.Application.Agents;
using SpecFlowAI.Application.DTOs;
using SpecFlowAI.Application.Llm;
using SpecFlowAI.Application.Mappings;
using SpecFlowAI.Application.Services;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Domain.Enums;
using SpecFlowAI.Infrastructure;
using SpecFlowAI.Infrastructure.Services;

namespace SpecFlowAI.Tests;

public class MetricsServiceTests
{
    private static SpecFlowAIDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<SpecFlowAIDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new SpecFlowAIDbContext(options);
    }

    [Fact]
    public async Task CalculateAsync_WithNoData_ReturnsZeroCompleteness()
    {
        using var db = CreateDbContext();
        var service = new MetricsService(db);
        var projectId = Guid.NewGuid();

        var result = await service.CalculateAsync(projectId);

        result.SpecCompleteness.Should().Be(0.0);
        result.StoryClarity.Should().Be(0.3);
        result.TestCoverage.Should().Be(0.1);
    }

    [Fact]
    public async Task CalculateAsync_WithStories_IncreasesClarity()
    {
        using var db = CreateDbContext();
        var projectId = Guid.NewGuid();
        var epicId = Guid.NewGuid();

        db.Epics.Add(new Epic { Id = epicId, ProjectId = projectId, Title = "Test Epic" });
        for (int i = 0; i < 5; i++)
            db.Stories.Add(new Story { Id = Guid.NewGuid(), EpicId = epicId, Title = $"Story {i}" });
        await db.SaveChangesAsync();

        var service = new MetricsService(db);
        var result = await service.CalculateAsync(projectId);

        result.StoryClarity.Should().BeGreaterThan(0.3);
    }

    [Fact]
    public async Task CalculateAsync_PersistsMetricToDb()
    {
        using var db = CreateDbContext();
        var service = new MetricsService(db);
        var projectId = Guid.NewGuid();

        await service.CalculateAsync(projectId);

        var metric = await db.Metrics.FirstOrDefaultAsync(m => m.ProjectId == projectId);
        metric.Should().NotBeNull();
    }
}

public class MappingExtensionsTests
{
    [Fact]
    public void ProjectToDto_MapsCorrectly()
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            Description = "Desc",
            Status = ProjectStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var dto = project.ToDto();

        dto.Name.Should().Be("Test");
        dto.Status.Should().Be("Active");
    }

    [Fact]
    public void EpicToDto_MapsCorrectly()
    {
        var epic = new Epic
        {
            Id = Guid.NewGuid(),
            ProjectId = Guid.NewGuid(),
            Title = "My Epic",
            Description = "Epic Desc"
        };

        var dto = epic.ToDto();

        dto.Title.Should().Be("My Epic");
        dto.Description.Should().Be("Epic Desc");
    }
}

public class AgentPipelineOrchestratorTests
{
    [Fact]
    public async Task GenerateSpecAsync_ExecutesAllAgents()
    {
        var mockAgents = new List<IAgent>();
        var agentTypes = new[] { "ProductManager", "TechLead", "QA", "Risk", "Refiner" };

        foreach (var type in agentTypes)
        {
            var mock = new Mock<IAgent>();
            mock.Setup(a => a.AgentType).Returns(type);
            mock.Setup(a => a.ExecuteAsync(It.IsAny<AgentContext>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new AgentResult(type, $"{{\"prd\":\"test\",\"epics\":[\"E1\"],\"stories\":[\"S1\"],\"acceptanceCriteria\":[\"AC1\"],\"technicalDesignDraft\":\"TD\"}}", true));
            mockAgents.Add(mock.Object);
        }

        var logger = new Microsoft.Extensions.Logging.Abstractions.NullLogger<AgentPipelineOrchestrator>();
        var orchestrator = new AgentPipelineOrchestrator(mockAgents, logger);

        var input = new IdeaInput("Test idea", Guid.NewGuid());
        var result = await orchestrator.GenerateSpecAsync(input);

        result.Should().NotBeNull();
        result.Prd.Should().NotBeEmpty();
    }
}

public class StubAiOrchestratorTests
{
    [Fact]
    public async Task GenerateSpecAsync_ReturnsStubData()
    {
        var orchestrator = new StubAiOrchestrator();
        var input = new IdeaInput("My idea", Guid.NewGuid());

        var result = await orchestrator.GenerateSpecAsync(input);

        result.Prd.Should().Contain("My idea");
        result.Epics.Should().NotBeEmpty();
        result.Stories.Should().NotBeEmpty();
        result.AcceptanceCriteria.Should().NotBeEmpty();
    }
}
