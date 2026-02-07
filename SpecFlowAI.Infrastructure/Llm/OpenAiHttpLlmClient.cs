using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SpecFlowAI.Application.Llm;

namespace SpecFlowAI.Infrastructure.Llm;

/// <summary>
/// OpenAI-compatible /v1/chat/completions endpoint’ine göre tasarlanmış HTTP LLM client.
/// Şu an için opsiyonel; konfigürasyon yapılmadan kullanılmaz.
/// </summary>
public class OpenAiHttpLlmClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenAiHttpLlmClient> _logger;

    public OpenAiHttpLlmClient(HttpClient httpClient, ILogger<OpenAiHttpLlmClient> logger, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;

        var baseUrl = configuration["Llm:BaseUrl"];
        var apiKey = configuration["Llm:ApiKey"];

        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        }
    }

    public async Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            model = request.Model,
            messages = request.Messages.Select(m => new { role = m.Role, content = m.Content }),
            temperature = request.Temperature,
            max_tokens = request.MaxTokens
        };

        using var response = await _httpClient.PostAsJsonAsync("/v1/chat/completions", payload, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("LLM call failed: {Status} {Body}", response.StatusCode, errorBody);
            throw new InvalidOperationException($"LLM call failed with status {response.StatusCode}");
        }

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var root = doc.RootElement;

        var content = root
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        return new LlmResponse(content);
    }
}

