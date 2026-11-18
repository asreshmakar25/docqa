using DocQa.Core.Models;

namespace DocQa.Core.Interfaces;

// The application's use cases for documents. The controller talks to
// this service only, never to the chunker or the store directly.
// That keeps controllers thin: they handle HTTP, the service holds the logic.
public interface IDocumentService
{
    int Ingest(string name, string text);              // split + save, returns number of chunks
    IEnumerable<DocumentSummary> List();
    IReadOnlyList<DocumentChunk> GetChunks(string name);
}