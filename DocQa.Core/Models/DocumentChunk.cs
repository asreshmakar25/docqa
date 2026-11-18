namespace DocQa.Core.Models;

// A "record" is an immutable data class: C# generates the constructor,
// properties, equality and ToString for you. Good for simple data objects.

// One piece of a document after splitting. Index = its position (0, 1, 2...),
// so we can tell the user which part of the document an answer came from.
public record DocumentChunk(string DocumentName, int Index, string Text);

// A short summary for listing documents: the name and how many chunks it has.
public record DocumentSummary(string Name, int Chunks);
