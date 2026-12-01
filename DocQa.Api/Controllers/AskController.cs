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

        try
{
    var result = await questions.AskAsync(request.Question, ct);
    return Ok(result);
}
catch (HttpRequestException)
{
    // The AI model couldn't be reached even after Polly's retries.
    // 503 = "temporarily unavailable, try again later" - more accurate than 500.
    return StatusCode(StatusCodes.Status503ServiceUnavailable,
        "The AI model is not available right now. Please try again in a moment.");
}
    }
}