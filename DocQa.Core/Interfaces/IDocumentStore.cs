using DocQa.Core.Models;

namespace DocQa.Core.Interfaces;

// Contract for "where chunks are stored".
// Core defines WHAT it needs; Infrastructure decides HOW (memory, SQL,
// vector database). This is dependency inversion: Core never references
// a database directly.
public interface IDocumentStore
{
    void Save(string name, IReadOnlyList<DocumentChunk> chunks); // add or replace a document
    IEnumerable<DocumentSummary> List();                        // all documents + chunk counts
    IReadOnlyList<DocumentChunk> GetChunks(string name);        // chunks of one document
    IReadOnlyList<DocumentChunk> AllChunks();                   // every chunk (used tomorrow for search)
}