using DocQa.Core.Interfaces;
using DocQa.Core.Models;

namespace DocQa.Core.Services;

// "Primary constructor" (C# 12): the parameters in the class header are the
// constructor. The DI container sees that DocumentService needs an ITextChunker
// and an IDocumentStore, and passes in whichever implementations are registered
// in Program.cs. This class never uses "new" to create its dependencies.
public class DocumentService(ITextChunker chunker, IDocumentStore store) : IDocumentService
{
    public int Ingest(string name, string text)
    {
        var chunks = chunker.Split(text)
            // Select with (t, i) gives each item AND its position, used as the chunk Index.
            .Select((t, i) => new DocumentChunk(name, i, t))
            .ToList();

        store.Save(name, chunks);
        return chunks.Count;
    }

    // "=>" is an expression-bodied member: a one-line method, the same as { return store.List(); }
    public IEnumerable<DocumentSummary> List() => store.List();

    public IReadOnlyList<DocumentChunk> GetChunks(string name) => store.GetChunks(name);
}