using DocQa.Core.Models;

namespace DocQa.Core.Interfaces;

// The "R" in RAG: find the chunks most relevant to a question.
// Today: simple keyword matching. Later: embeddings + vector search - same interface.
public interface IRetriever
{
    IReadOnlyList<DocumentChunk> FindRelevant(string question, int top = 3);
}