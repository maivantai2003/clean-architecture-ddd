using Ai.Application.Abstractions.Persistence;
using Ai.Application.Abstractions.Security;
using Ai.Application.Common.Results;
using MediatR;

namespace Ai.Application.Features.Conversations.Queries;

public sealed class GetUserConversationsQueryHandler(
    IConversationRepository conversations,
    ICurrentUser currentUser)
    : IRequestHandler<GetUserConversationsQuery, Result<UserConversationsResponse>>
{
    public async Task<Result<UserConversationsResponse>> Handle(
        GetUserConversationsQuery request,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var items = await conversations.GetByUserAsync(
            currentUser.UserId,
            currentUser.TenantId,
            (page - 1) * pageSize,
            pageSize,
            cancellationToken);

        return Result<UserConversationsResponse>.Success(
            new UserConversationsResponse(
                items.Select(conversation => new UserConversationItem(
                    conversation.Id,
                    conversation.Title,
                    conversation.CreatedAt,
                    conversation.UpdatedAt)).ToList(),
                page,
                pageSize));
    }
}
