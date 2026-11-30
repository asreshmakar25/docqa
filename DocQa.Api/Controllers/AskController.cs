using DocQa.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocQa.Api.Controllers;

// The JSON body the client sends: { "question": "What is RAG?" }
public record AskRequest(string Question);

[ApiController]
[Route("api/[controller]")]   // -> /api/Ask
public class AskController(IQuestionService questions) : ControllerBase
{
    // POST /api/Ask
    // ASP.NET passes a CancellationToken that fires if the caller disconnects;
    // we pass it all the way down to the HTTP call to the model.
    [HttpPost]
    public async Task<IActionResult> Ask(AskRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Question is required.");

        var result = await questions.AskAsync(request.Question, ct);
        return Ok(result);
    }
}