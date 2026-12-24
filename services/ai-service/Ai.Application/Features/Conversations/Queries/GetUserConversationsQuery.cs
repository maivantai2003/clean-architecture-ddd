using Ai.Application.Common.Results;
using MediatR;

namespace Ai.Application.Features.Conversations.Queries;

public sealed record GetUserConversationsQuery(int Page = 1, int PageSize = 20)
    : IRequest<Result<UserConversationsResponse>>;

public sealed record UserConversationsResponse(
    IReadOnlyList<UserConversationItem> Conversations,
    int Page,
    int PageSize);

public sealed record UserConversationItem(
    Guid Id,
    string Title,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
