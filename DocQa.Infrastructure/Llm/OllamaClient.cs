using System.Text;
using System.Text.Json;
using DocQa.Core.Interfaces;

namespace DocQa.Infrastructure.Llm;

// A second implementation of Core's ILlmClient, using a local Ollama model.
// Core, the controllers and QuestionService don't change at all - that's the
// point of the interface: swapping the AI provider = one new class + one config value.
public class OllamaClient(HttpClient http, OllamaOptions options) : ILlmClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        // Ollama's chat API: model + messages, like OpenAI.
        // Stream = false -> wait for the whole answer in one response.
        var request = new OllamaChatRequest(
            options.Model,
            [new("system", systemPrompt), new("user", userPrompt)],
            Stream: false,
            Options: new OllamaRequestOptions(Temperature: 0.2));

        var json = JsonSerializer.Serialize(request, JsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await http.PostAsync($"{options.BaseUrl}/api/chat", content, ct);
        var raw = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Ollama ({options.BaseUrl}, model {options.Model}) returned {(int)response.StatusCode}: {raw[..Math.Min(raw.Length, 500)]}");

        var body = JsonSerializer.Deserialize<OllamaChatResponse>(raw, JsonOptions);

        // Ollama returns the answer in message.content
        return body?.Message?.Content ?? "(no answer)";
    }

    public record ChatMessage(string Role, string Content);
    public record OllamaRequestOptions(double Temperature);
    public record OllamaChatRequest(string Model, IReadOnlyList<ChatMessage> Messages, bool Stream, OllamaRequestOptions Options);
    public record OllamaChatResponse(ChatMessage? Message);
}