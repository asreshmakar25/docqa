using DocQa.Core.Interfaces;
using DocQa.Core.Services;
using DocQa.Infrastructure.Llm;
using DocQa.Infrastructure.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Services ----
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Documents
builder.Services.AddSingleton<ITextChunker, TextChunker>();
builder.Services.AddSingleton<IDocumentStore, InMemoryDocumentStore>();
builder.Services.AddScoped<IDocumentService, DocumentService>();

// RAG: retrieval + question answering
builder.Services.AddSingleton<IRetriever, KeywordRetriever>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
// ---- AI provider: chosen by configuration, not by code ----
// "Llm:Provider" = "Ollama" (local, default) or "GitHub" (retired - kept only as an example).
var provider = builder.Configuration["Llm:Provider"] ?? "Ollama";

if (provider.Equals("GitHub", StringComparison.OrdinalIgnoreCase))
{
    var ghOptions = builder.Configuration.GetSection("GitHubModels").Get<GitHubModelsOptions>() ?? new();
    builder.Services.AddSingleton(ghOptions);
    builder.Services.AddHttpClient<ILlmClient, GitHubModelsClient>();
}
else
{
    var ollamaOptions = builder.Configuration.GetSection("Ollama").Get<OllamaOptions>() ?? new();
    builder.Services.AddSingleton(ollamaOptions);
    // A local model can be slow on first load, so allow up to 3 minutes.
    builder.Services.AddHttpClient<ILlmClient, OllamaClient>(c => c.Timeout = TimeSpan.FromMinutes(3));
}

var app = builder.Build();

// ---- Pipeline ----
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

app.Run();