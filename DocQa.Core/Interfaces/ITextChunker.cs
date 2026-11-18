namespace DocQa.Core.Interfaces;

// Contract for "how to split text into chunks".
// Behind an interface so we can swap the strategy later
// (e.g. split by tokens or by headings) without changing the callers.
public interface ITextChunker
{
    // IReadOnlyList = the caller can read the result but not modify it.
    IReadOnlyList<string> Split(string text);
}