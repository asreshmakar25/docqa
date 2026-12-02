using DocQa.Core.Services;

namespace DocQa.Core.Tests;

// Tests follow Arrange - Act - Assert (AAA).
public class TextChunkerTests
{
    private readonly TextChunker _chunker = new();   // TextChunker has no dependencies, so no mocks

    [Fact]   // [Fact] = one test case
    public void Split_ShortText_ReturnsSingleChunk()
    {
        // Act
        var chunks = _chunker.Split("Hello world.");

        // Assert
        Assert.Single(chunks);
        Assert.Equal("Hello world.", chunks[0]);
    }

    [Fact]
    public void Split_EmptyText_ReturnsNoChunks()
    {
        Assert.Empty(_chunker.Split("   "));
    }

    [Fact]
    public void Split_LongText_CreatesOverlappingChunksOfAtMost800Chars()
    {
        // Arrange: about 3,800 characters of sentences
        var text = string.Join(" ", Enumerable.Repeat("This is a sentence.", 200));

        // Act
        var chunks = _chunker.Split(text);

        // Assert
        Assert.True(chunks.Count > 1);                               // it was split
        Assert.All(chunks, c => Assert.True(c.Length <= 800));      // no chunk too big
        var endOfFirst = chunks[0][^50..];                          // last 50 characters of chunk 0
        Assert.Contains(endOfFirst.Trim(), chunks[1]);              // ...repeated in chunk 1 = overlap
    }
}