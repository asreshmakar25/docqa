using DocQa.Core.Interfaces;
using DocQa.Core.Models;

namespace DocQa.Core.Services;

// Simple retrieval: score each chunk by how many of the question's WORDS it contains.
// Whole-word matching: "rag" must not match "storage".
// Still a weakness: "salary" won't match "pay" - embeddings fix that by comparing meaning.
public class KeywordRetriever(IDocumentStore store) : IRetriever
{
    // Very common words that would match almost every chunk, so we ignore them.
    private static readonly HashSet<string> StopWords =
        ["the", "and", "what", "how", "does", "why", "for", "are", "with", "this", "that", "you", "can", "is"];

    // Characters that separate words in normal text.
    private static readonly char[] Separators =
        [' ', ',', '.', '?', '!', ':', ';', '\n', '\r', '\t', '(', ')', '[', ']', '"', '\'', '/', '-', '<', '>'];

    public IReadOnlyList<DocumentChunk> FindRelevant(string question, int top = 3)
    {
        var questionWords = Tokenize(question);
        if (questionWords.Count == 0) return [];

        return store.AllChunks()
            .Select(c =>
            {
                // Split the chunk into words too, then compare word-to-word (not substrings).
                var chunkWords = Tokenize(c.Text);
                return new { Chunk = c, Score = questionWords.Count(chunkWords.Contains) };
            })
            .Where(x => x.Score > 0)              // ignore chunks with no matching word
            .OrderByDescending(x => x.Score)      // best matches first
            .Take(top)                            // only the top 3 go to the AI
            .Select(x => x.Chunk)
            .ToList();
    }

    // Lowercase words, dropping short words and stop words.
    // HashSet = fast "does this word exist?" lookups.
    private static HashSet<string> Tokenize(string text) =>
        text.Split(Separators, StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.ToLowerInvariant())
            .Where(w => w.Length > 2 && !StopWords.Contains(w))
            .ToHashSet();
}