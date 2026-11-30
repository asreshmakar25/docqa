namespace DocQa.Core.Interfaces;

// Contract for "talk to an AI model". Core doesn't know WHICH model or provider.
// Today: GitHub Models. Later: Azure OpenAI or Ollama - only Infrastructure changes.
public interface ILlmClient
{
    // CancellationToken: if the user cancels the request, we stop waiting
    // (and stop paying for tokens we no longer need).
    Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken ct = default);
}