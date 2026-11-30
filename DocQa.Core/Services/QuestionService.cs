using DocQa.Core.Interfaces;
using DocQa.Core.Models;

namespace DocQa.Core.Services;

// The full RAG flow: Retrieve -> Augment (build the prompt) -> Generate (ask the model).
public class QuestionService(IRetriever retriever, ILlmClient llm) : IQuestionService
{
    // System prompt = the model's standing instructions.
    // "ONLY the provided context" reduces hallucination (the model inventing answers).
    // """ ... """ is a C# 11 raw string literal: multi-line text without escaping.
    private const string SystemPrompt = """
        You answer questions using ONLY the provided context.
        If the answer is not in the context, say: "I couldn't find that in the documents."
        Keep answers short and clear.
        """;

    public async Task<AskResult> AskAsync(string question, CancellationToken ct = default)
    {
        // 1. RETRIEVE: find the most relevant chunks.
        var chunks = retriever.FindRelevant(question);

        // No match: don't call the model at all (saves money, avoids a made-up answer).
        if (chunks.Count == 0)
            return new AskResult("I couldn't find anything related in the uploaded documents.", []);

        // 2. AUGMENT: put the chunks into the prompt, labelled with their source.
        var context = string.Join("\n\n---\n\n",
            chunks.Select(c => $"[{c.DocumentName} #{c.Index}]\n{c.Text}"));

        var userPrompt = $"Context:\n{context}\n\nQuestion: {question}";

        // 3. GENERATE: the model writes the answer from that context.
        var answer = await llm.CompleteAsync(SystemPrompt, userPrompt, ct);

        return new AskResult(answer, chunks);
    }
}