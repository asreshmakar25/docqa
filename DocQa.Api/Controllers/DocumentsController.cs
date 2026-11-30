using DocQa.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocQa.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   // -> /api/Documents
public class DocumentsController(IDocumentService documents) : ControllerBase
{
    private const long MaxFileBytes = 5 * 1024 * 1024; // 5 MB

    // POST /api/Documents - upload a .txt or .md file.
    // [RequestSizeLimit] makes the server reject bigger requests before they are read into memory.
    [HttpPost]
    [RequestSizeLimit(MaxFileBytes)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken ct)
    {
        // "IFormFile?" = optional. With <Nullable>enable</Nullable>, a non-nullable parameter
        // is treated as REQUIRED by [ApiController], which caused the automatic 400 when a client
        // (like Scalar) sent the file under a different form key.
        // Fallback: if there's no field called "file", take the first file in the form.
        if (file is null && Request.HasFormContentType)
            file = Request.Form.Files.FirstOrDefault();

        // Validate input first (fail fast).
        if (file is null || file.Length == 0)
            return BadRequest("Please upload a non-empty file.");

        if (file.Length > MaxFileBytes)
            return BadRequest("File is too large (max 5 MB).");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".txt" or ".md"))
            return BadRequest("Only .txt or .md files for now.");

        // Read the text. Passing ct stops the read if the client disconnects.
        using var reader = new StreamReader(file.OpenReadStream());
        var text = await reader.ReadToEndAsync(ct);

        // The controller only handles HTTP; the service does the real work.
        var count = documents.Ingest(file.FileName, text);

        return Ok(new { document = file.FileName, chunks = count });
    }

    // GET /api/Documents - list uploaded documents.
    [HttpGet]
    public IActionResult List() => Ok(documents.List());

    // GET /api/Documents/{name}/chunks - see how a document was split.
    [HttpGet("{name}/chunks")]
    public IActionResult Chunks(string name) => Ok(documents.GetChunks(name));
}