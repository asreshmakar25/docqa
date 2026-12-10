# DocQa – Document Q&A with RAG (.NET 10)
[![CI](https://github.com/asreshmakar25/docqa/actions/workflows/ci.yml/badge.svg)](https://github.com/asreshmakar25/docqa/actions/workflows/ci.yml)

Upload text documents and ask questions about them. The API finds the most relevant
parts of your documents and asks a local LLM to answer **only from that content**,
returning the answer together with its sources.

## Tech stack
- **.NET 10 / ASP.NET Core Web API** – controllers, built-in DI, OpenAPI + Scalar
- **Ollama** (llama3.2) – local LLM, no API key, data stays on the machine
- **Polly v8** via `Microsoft.Extensions.Http.Resilience` – retries, timeouts
- **xUnit + Moq** – unit tests
- Angular 22 front end – *in progress*
- **GitHub Actions** – CI builds and runs the tests on every push and pull request

## Architecture
```
DocQa.Api             → HTTP: controllers, Program.cs (DI wiring, resilience)
DocQa.Core            → business logic: models, interfaces, chunking, retrieval, RAG flow
DocQa.Infrastructure  → outside world: in-memory store, Ollama client
DocQa.Core.Tests      → unit tests for Core
```
Dependency rule: **Api → Core ← Infrastructure**. Core depends on nothing; it defines
interfaces (`IDocumentStore`, `IRetriever`, `ILlmClient`…) that Infrastructure implements.

### Flow
1. **Upload** `POST /api/Documents` → read text → split into ~800-char chunks with 100-char overlap → store
2. **Ask** `POST /api/Ask` → find top 3 chunks (whole-word keyword match) → build prompt
   (system rules + labelled chunks + question) → LLM → answer + sources

## Design decisions
- **Interfaces at the boundaries** – the LLM provider was switched from GitHub Models (retired)
  to Ollama by adding one class and changing one registration; business logic untouched.
- **Grounded answers** – the system prompt tells the model to answer only from the context,
  and the API skips the model entirely when no chunk matches (no made-up answers, no wasted calls).
- **Resilience** – total timeout, 3 retries with exponential backoff + jitter for transient
  errors only, per-attempt timeout. If the model is still unreachable, the API returns **503**.
- **Upload safety** – 5 MB limit, .txt/.md only, cancellation support.

## Run it locally
Prerequisites: .NET 10 SDK, [Ollama](https://ollama.com)

```bash
ollama pull llama3.2
cd DocQa.Api
dotnet run
```
Open **http://localhost:5245** (Scalar test page).

```powershell
# Upload
curl.exe -F "file=@notes.txt" http://localhost:5245/api/Documents

# Ask
Invoke-RestMethod -Method Post -Uri http://localhost:5245/api/Ask `
  -ContentType "application/json" -Body '{"question":"What is RAG?"}'
```

## Tests
```bash
dotnet test
```
`QuestionService` is tested with mocked `IRetriever` and `ILlmClient`, so tests run in
milliseconds without an AI server.

## Roadmap
- Embeddings + vector search (match by meaning, not exact words)
- Persistent storage (database / vector store)
- Angular chat UI
- Health checks, streaming responses