using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DocQa.Core.Interfaces;

namespace DocQa.Infrastructure.Llm;

// Implements Core's ILlmClient by calling GitHub Models over plain HTTP
// (OpenAI-compatible "chat completions" format).
public class GitHubModelsClient(HttpClient http, GitHubModelsOptions options) : ILlmClient
{
    // Web defaults = camelCase property names, case-insensitive reading.
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        var request = new ChatRequest(
            options.Model,
            [new("system", systemPrompt), new("user", userPrompt)],
            Temperature: 0.2);

        // Serialise to a string first. StringContent sends a Content-Length header;
        // JsonContent streams the body "chunked", which some API gateways don't read.
        var json = JsonSerializer.Serialize(request, JsonOptions);

        using var message = new HttpRequestMessage(HttpMethod.Post, options.Endpoint)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.Token);
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        message.Headers.Add("X-GitHub-Api-Version", "2022-11-28");

        using var response = await http.SendAsync(message, ct);

        // Read the raw text first so any error shows exactly what the API returned.
        var raw = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode || !raw.TrimStart().StartsWith('{'))
            throw new HttpRequestException(
                $"GitHub Models ({options.Endpoint}, model {options.Model}) returned " +
                $"{(int)response.StatusCode} {response.StatusCode}: {raw[..Math.Min(raw.Length, 500)]}");

        var body = JsonSerializer.Deserialize<ChatResponse>(raw, JsonOptions);

        // The answer is in choices[0].message.content
        return body?.Choices.FirstOrDefault()?.Message.Content ?? "(no answer)";
    }

    // Records matching the API's JSON shape.
    public record ChatMessage(string Role, string Content);
    public record ChatRequest(string Model, IReadOnlyList<ChatMessage> Messages, double Temperature);
    public record ChatResponse(IReadOnlyList<Choice> Choices);
    public record Choice(ChatMessage Message);
}