using DocQa.Core.Models;

namespace DocQa.Core.Interfaces;

// The use case the controller calls: "answer this question from the documents".
public interface IQuestionService
{
    Task<AskResult> AskAsync(string question, CancellationToken ct = default);
}