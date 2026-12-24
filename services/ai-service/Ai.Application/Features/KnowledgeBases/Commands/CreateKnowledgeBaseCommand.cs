using Ai.Application.Common.Results;
using MediatR;

namespace Ai.Application.Features.KnowledgeBases.Commands;

public sealed record CreateKnowledgeBaseCommand(string Name, string? Description)
    : IRequest<Result<CreateKnowledgeBaseResponse>>;

public sealed record CreateKnowledgeBaseResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTimeOffset CreatedAt);
