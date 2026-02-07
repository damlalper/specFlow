using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SpecFlowAI.Api.Middleware;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Infrastructure;
using SpecFlowAI.Application.Services;
using SpecFlowAI.Application.Llm;
using SpecFlowAI.Infrastructure.Llm;
using SpecFlowAI.Infrastructure.Services;
using SpecFlowAI.Application.Agents;
using Hangfire;
using Hangfire.SqlServer;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/specflowai-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<SpecFlowAIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
                         ?? "Server=(localdb)\\MSSQLLocalDB;Database=SpecFlowAIDb;Trusted_Connection=True;TrustServerCertificate=True;"));

// Validation
builder.Services
    .AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Project>();

// Health Checks
builder.Services.AddHealthChecks();

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:SecretKey"] ?? "SpecFlowAI-Super-Secret-Key-Change-In-Production-2024!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "SpecFlowAI";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "SpecFlowAI-Clients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

// CORS (for frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// LLM Client
builder.Services.AddHttpClient<OpenAiHttpLlmClient>();
builder.Services.AddScoped<ILlmClient, StubLlmClient>();

// AI Agents (pipeline order: ProductManager → TechLead → QA → Risk → Refiner)
builder.Services.AddScoped<IAgent, ProductManagerAgent>();
builder.Services.AddScoped<IAgent, TechLeadAgent>();
builder.Services.AddScoped<IAgent, QaAgent>();
builder.Services.AddScoped<IAgent, RiskAgent>();
builder.Services.AddScoped<IAgent, RefinerAgent>();

// Orchestrator & Services
builder.Services.AddScoped<IAiOrchestrator, AgentPipelineOrchestrator>();
builder.Services.AddScoped<IQaService, LlmBasedQaService>();
builder.Services.AddScoped<IMetricsService, MetricsService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// In-Memory Caching
builder.Services.AddMemoryCache();

// Hangfire (background jobs)
var hangfireConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=SpecFlowAIDb;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(hangfireConnectionString, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));
builder.Services.AddHangfireServer();

var app = builder.Build();

// Auto-apply migrations in development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<SpecFlowAIDbContext>();
    await dbContext.Database.MigrateAsync();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapHangfireDashboard("/hangfire");
app.MapControllers();

await app.RunAsync();
