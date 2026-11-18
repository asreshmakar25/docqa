using DocQa.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocQa.Api.Controllers;

// [ApiController] adds automatic model validation and 400 responses.
// Route "api/[controller]" becomes /api/Documents (the class name minus "Controller").
[ApiController]
[Route("api/[controller]")]
public class DocumentsController(IDocumentService documents) : ControllerBase
{
    // POST /api/Documents — upload a .txt or .md file.
    // IFormFile = the uploaded file from a multipart/form-data request.
    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        // Validate input first (fail fast).
        if (file is null || file.Length == 0)
            return BadRequest("File is empty.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".txt" or ".md"))   // C# pattern matching: "not one of these"
            return BadRequest("Only .txt or .md files for now.");

        // Read the file as text. "using" closes the stream automatically when done.
        using var reader = new StreamReader(file.OpenReadStream());
        var text = await reader.ReadToEndAsync();

        // The controller only handles HTTP; the service does the real work.
        var count = documents.Ingest(file.FileName, text);

        return Ok(new { document = file.FileName, chunks = count });
    }

    // GET /api/Documents — list uploaded documents.
    [HttpGet]
    public IActionResult List() => Ok(documents.List());

    // GET /api/Documents/{name}/chunks — see how a document was split.
    [HttpGet("{name}/chunks")]
    public IActionResult Chunks(string name) => Ok(documents.GetChunks(name));
}