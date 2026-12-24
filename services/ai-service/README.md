# AI service

The service is isolated from other service projects and owns its SQL Server
database, conversations, knowledge bases, document metadata, and vector chunks.
It uses JWT claims issued by the existing authentication service (`sub` and
optionally `tenant_id`).

## Configuration

Set secrets through environment variables or a local .NET secret store. Do not
commit API keys, JWT signing keys, or database credentials.

| Setting | Required for | Example environment variable |
| --- | --- | --- |
| `ConnectionStrings:AiService` | All database-backed endpoints | `ConnectionStrings__AiService` |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:SecretKey` | Starting the API | `Jwt__Issuer`, `Jwt__Audience`, `Jwt__SecretKey` |
| `OpenAI:ApiKey` | Chat and document indexing | `OpenAI__ApiKey` |
| `OpenAI:ChatModel`, `OpenAI:EmbeddingModel` | Chat and document indexing | `OpenAI__ChatModel`, `OpenAI__EmbeddingModel` |
| `Cloudinary:CloudName`, `Cloudinary:ApiKey`, `Cloudinary:ApiSecret` | PDF uploads | `Cloudinary__CloudName`, `Cloudinary__ApiKey`, `Cloudinary__ApiSecret` |

The JWT issuer, audience, and signing key must match the authentication
service. Use a sufficiently strong signing key. Cloudinary uploads use
authenticated assets; the API does not expose public file URLs.

## Database

Apply the checked-in EF migration to the AI service database before deployment:

```powershell
$env:ConnectionStrings__AiService = "<AI service SQL Server connection string>"
dotnet ef database update --project Ai.Infrastructure --startup-project Ai.WebAPI
```

Create a new migration after changing the AI service data model:

```powershell
$env:ConnectionStrings__AiService = "<AI service SQL Server connection string>"
dotnet ef migrations add <MigrationName> --project Ai.Infrastructure --startup-project Ai.WebAPI --output-dir Persistence/Migrations
```

The SQL vector store currently scans at most 5,000 chunks per knowledge base;
larger knowledge bases fail explicitly rather than silently returning partial
search results. Replace it with a dedicated vector index before scaling beyond
that bound.

## HTTP API

All routes below require a bearer access token:

- `POST /api/conversations` — create a conversation.
- `GET /api/conversations` — list the caller's conversations.
- `GET /api/conversations/{id}/messages` — get conversation history.
- `POST /api/conversations/{id}/messages` — send a prompt; optionally include
  `knowledgeBaseId` to use RAG.
- `POST /api/knowledge-bases` — create a private knowledge base.
- `POST /api/knowledge-bases/{id}/documents` — upload and index a PDF (15 MB
  maximum) into private Cloudinary storage.
- `GET /health` — liveness check.

Run locally with `dotnet run --project Ai.WebAPI` from this directory. The API
serves Swagger in the Development environment.
