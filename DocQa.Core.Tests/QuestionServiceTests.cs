using DocQa.Core.Interfaces;
using DocQa.Core.Models;
using DocQa.Core.Services;
using Moq;

namespace DocQa.Core.Tests;

public class QuestionServiceTests
{
    [Fact]
    public async Task AskAsync_NoRelevantChunks_DoesNotCallTheModel()
    {
        // Arrange: a fake retriever that finds nothing, and a fake LLM
        var retriever = new Mock<IRetriever>();
        retriever.Setup(r => r.FindRelevant(It.IsAny<string>(), It.IsAny<int>()))
                 .Returns(new List<DocumentChunk>());
        var llm = new Mock<ILlmClient>();
        var service = new QuestionService(retriever.Object, llm.Object);

        // Act
        var result = await service.AskAsync("What is RAG?");

        // Assert: friendly answer, no sources, and the model was NEVER called (saves time/cost)
        Assert.Contains("couldn't find", result.Answer);
        Assert.Empty(result.Sources);
        llm.Verify(l => l.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
                   Times.Never);
    }

    [Fact]
    public async Task AskAsync_WithChunks_SendsChunksToModelAndReturnsAnswer()
    {
        // Arrange: the retriever returns one chunk; the fake LLM returns a fixed answer
        var chunk = new DocumentChunk("notes.txt", 6, "RAG stands for Retrieval-Augmented Generation.");
        var retriever = new Mock<IRetriever>();
        retriever.Setup(r => r.FindRelevant("What is RAG?", It.IsAny<int>()))
                 .Returns(new List<DocumentChunk> { chunk });

        var llm = new Mock<ILlmClient>();
        llm.Setup(l => l.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
           .ReturnsAsync("RAG is Retrieval-Augmented Generation.");

        var service = new QuestionService(retriever.Object, llm.Object);

        // Act
        var result = await service.AskAsync("What is RAG?");

        // Assert: the answer and the source come back...
        Assert.Equal("RAG is Retrieval-Augmented Generation.", result.Answer);
        Assert.Single(result.Sources);

        // ...and the prompt sent to the model contained the chunk text AND its source label, exactly once
        llm.Verify(l => l.CompleteAsync(
                It.IsAny<string>(),
                It.Is<string>(prompt => prompt.Contains("RAG stands for") && prompt.Contains("[notes.txt #6]")),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}