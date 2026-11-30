namespace DocQa.Infrastructure.Llm;

// Settings for a local Ollama server. No token needed - it runs on this machine.
public class OllamaOptions
{
    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "llama3.2";
}