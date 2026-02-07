using Microsoft.EntityFrameworkCore;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Domain.Enums;

namespace SpecFlowAI.Infrastructure;

public class SpecFlowAIDbContext : DbContext
{
    public SpecFlowAIDbContext(DbContextOptions<SpecFlowAIDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectVersion> ProjectVersions => Set<ProjectVersion>();
    public DbSet<Prd> Prds => Set<Prd>();
    public DbSet<Epic> Epics => Set<Epic>();
    public DbSet<Story> Stories => Set<Story>();
    public DbSet<AcceptanceCriteria> AcceptanceCriteria => Set<AcceptanceCriteria>();
    public DbSet<AgentOutput> AgentOutputs => Set<AgentOutput>();
    public DbSet<QAReport> QAReports => Set<QAReport>();
    public DbSet<Metric> Metrics => Set<Metric>();
    public DbSet<DecisionLog> DecisionLogs => Set<DecisionLog>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Project
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasMany(e => e.Versions)
                .WithOne(v => v.Project)
                .HasForeignKey(v => v.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Prds)
                .WithOne(p => p.Project)
                .HasForeignKey(p => p.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Epics)
                .WithOne(e2 => e2.Project)
                .HasForeignKey(e2 => e2.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.AgentOutputs)
                .WithOne(a => a.Project)
                .HasForeignKey(a => a.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.QAReports)
                .WithOne(q => q.Project)
                .HasForeignKey(q => q.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Metrics)
                .WithOne(m => m.Project)
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.DecisionLogs)
                .WithOne(d => d.Project)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedAt);
        });

        // ProjectVersion
        modelBuilder.Entity<ProjectVersion>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.VersionNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Summary).HasMaxLength(2000);
            entity.HasIndex(e => e.ProjectId);
        });

        // Prd
        modelBuilder.Entity<Prd>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Content).IsRequired();
            entity.HasIndex(e => e.ProjectId);
        });

        // Epic
        modelBuilder.Entity<Epic>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(2000);

            entity.HasMany(e => e.Stories)
                .WithOne(s => s.Epic)
                .HasForeignKey(s => s.EpicId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.ProjectId);
        });

        // Story
        modelBuilder.Entity<Story>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(2000);

            entity.HasMany(e => e.AcceptanceCriteria)
                .WithOne(ac => ac.Story)
                .HasForeignKey(ac => ac.StoryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.EpicId);
        });

        // AcceptanceCriteria
        modelBuilder.Entity<AcceptanceCriteria>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            entity.HasIndex(e => e.StoryId);
        });

        // AgentOutput
        modelBuilder.Entity<AgentOutput>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AgentType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Payload).IsRequired();
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.AgentType);
        });

        // QAReport
        modelBuilder.Entity<QAReport>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Summary).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Details).IsRequired();
            entity.HasIndex(e => e.ProjectId);
        });

        // Metric
        modelBuilder.Entity<Metric>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.CalculatedAt);
        });

        // DecisionLog
        modelBuilder.Entity<DecisionLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.MadeBy).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.ProjectId);
        });

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Role)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasMany(e => e.Projects)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
