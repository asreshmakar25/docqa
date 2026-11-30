namespace DocQa.Infrastructure.Llm;

// Settings for GitHub Models, read from configuration.
// Endpoint and Model have defaults; Token comes from user-secrets (never from code or Git).
public class GitHubModelsOptions
{
    public string Endpoint { get; set; } = "https://models.github.ai/inference/chat/completions";
    public string Model { get; set; } = "openai/gpt-4.1-mini";
    public string Token { get; set; } = "";
}