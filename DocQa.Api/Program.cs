using DocQa.Core.Interfaces;
using DocQa.Core.Services;
using DocQa.Infrastructure.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Services: what the app has (dependency injection registrations) ----
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// "When someone asks for interface X, give them class Y."
// Singleton = one shared instance for the whole app:
//   - TextChunker has no state, so one instance is enough
//   - The store holds the documents in memory, so it MUST be shared, or data is lost
builder.Services.AddSingleton<ITextChunker, TextChunker>();
builder.Services.AddSingleton<IDocumentStore, InMemoryDocumentStore>();
// Scoped = a new instance per HTTP request. The service is stateless and per-request.
// A scoped service may depend on singletons (safe); the reverse is a "captive dependency" bug.
builder.Services.AddScoped<IDocumentService, DocumentService>();

var app = builder.Build();

// ---- Pipeline: what happens to each request, in order ----
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json - API description (built into .NET 9+)
    app.MapScalarApiReference();    // /scalar - test UI that reads that JSON
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Open /scalar when someone visits the root URL; hidden from the API docs.
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

app.Run();