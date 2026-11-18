using DocQa.Core.Interfaces;

namespace DocQa.Core.Services;

// Why chunk at all? An LLM can only read a limited amount of text, and every
// token costs money. We send it only the few chunks relevant to the question.
public class TextChunker : ITextChunker
{
    private const int ChunkSize = 800; // target characters per chunk
    private const int Overlap = 100;   // characters repeated between neighbouring chunks,
                                       // so a sentence cut at a boundary still appears whole somewhere

    public IReadOnlyList<string> Split(string text)
    {
        var chunks = new List<string>();

        // Normalise Windows line endings (\r\n) to \n so breaks are found consistently.
        text = text.Replace("\r\n", "\n").Trim();
        int start = 0;

        while (start < text.Length)
        {
            // Default end: start + 800, or the end of the text if that comes first.
            int end = Math.Min(start + ChunkSize, text.Length);

            if (end < text.Length)
            {
                // Prefer to cut at a paragraph break (\n\n), searching backwards from 'end'...
                int breakAt = text.LastIndexOf("\n\n", end, end - start);
                // ...otherwise at the end of a sentence (". ").
                if (breakAt <= start) breakAt = text.LastIndexOf(". ", end, end - start);
                // Only use the break if it isn't too early, so chunks don't get tiny.
                if (breakAt > start + ChunkSize / 2) end = breakAt + 1;
            }

            // text[start..end] is C# range syntax = Substring(start, end - start).
            chunks.Add(text[start..end].Trim());

            if (end >= text.Length) break; // reached the end of the document

            // Step back by 'Overlap' so the next chunk repeats the last 100 characters.
            start = end - Overlap;
        }
        return chunks;
    }
}