using System.Collections.Concurrent;
using DocQa.Core.Interfaces;
using DocQa.Core.Models;

namespace DocQa.Infrastructure.Storage;

// Infrastructure IMPLEMENTS the interface that Core defined.
// For now we keep documents in memory; later this class could be swapped for
// SQL Server or a vector database without changing Core or the controller.
public class InMemoryDocumentStore : IDocumentStore
{
    // ConcurrentDictionary = a thread-safe dictionary. Web requests run in parallel,
    // so two uploads at once must not corrupt the data.
    // OrdinalIgnoreCase = "Test.txt" and "test.txt" are treated as the same document.
    private readonly ConcurrentDictionary<string, IReadOnlyList<DocumentChunk>> _docs =
        new(StringComparer.OrdinalIgnoreCase);

    // Add the document, or replace it if a document with that name already exists.
    public void Save(string name, IReadOnlyList<DocumentChunk> chunks) => _docs[name] = chunks;

    public IEnumerable<DocumentSummary> List() =>
        _docs.Select(d => new DocumentSummary(d.Key, d.Value.Count));

    // TryGetValue avoids an exception if the name isn't found; [] = an empty list (C# 12 collection expression).
    public IReadOnlyList<DocumentChunk> GetChunks(string name) =>
        _docs.TryGetValue(name, out var chunks) ? chunks : [];

    // SelectMany flattens "list of lists" into one list of all chunks.
    public IReadOnlyList<DocumentChunk> AllChunks() =>
        _docs.Values.SelectMany(c => c).ToList();
}