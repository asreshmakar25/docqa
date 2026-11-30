namespace DocQa.Core.Models;

// What /api/ask returns: the AI's answer plus the chunks it was based on.
// Returning sources lets the user check the answer - important for trust in AI output.
public record AskResult(string Answer, IReadOnlyList<DocumentChunk> Sources);