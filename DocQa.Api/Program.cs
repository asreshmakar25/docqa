using DocQa.Core.Interfaces;
using DocQa.Core.Services;
using DocQa.Infrastructure.Llm;
using DocQa.Infrastructure.Storage;
using Scalar.AspNetCore;
using Microsoft.Extensions.Http.Resilience;
using Polly;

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
// var provider = builder.Configuration["Llm:Provider"] ?? "Ollama";

// if (provider.Equals("GitHub", StringComparison.OrdinalIgnoreCase))
// {
//     var ghOptions = builder.Configuration.GetSection("GitHubModels").Get<GitHubModelsOptions>() ?? new();
//     builder.Services.AddSingleton(ghOptions);
//     builder.Services.AddHttpClient<ILlmClient, GitHubModelsClient>();
// }
// else
// {
    var ollamaOptions = builder.Configuration.GetSection("Ollama").Get<OllamaOptions>() ?? new();
    builder.Services.AddSingleton(ollamaOptions);

    builder.Services.AddHttpClient<ILlmClient, OllamaClient>(c =>
        {
            // Timeouts are handled by the resilience pipeline below, not by HttpClient.
            c.Timeout = Timeout.InfiniteTimeSpan;
        })
        .AddResilienceHandler("ollama", pipeline =>
        {
            // Outer -> inner, in the order added.

            // 1. Total timeout: give up after 6 minutes, all attempts together.
            pipeline.AddTimeout(TimeSpan.FromMinutes(6));

            // 2. Retry up to 3 times on TRANSIENT errors only (5xx, 408, 429, network, timeout).
            //    Never on 400/404 - a bad request would just fail again.
            pipeline.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential, // 1s, 2s, 4s...
                UseJitter = true,                           // random spread, so clients don't all retry together
                Delay = TimeSpan.FromSeconds(1)
            });

            // 3. Per-attempt timeout: one attempt may take at most 2 minutes.
            pipeline.AddTimeout(TimeSpan.FromMinutes(2));
        });
// }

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