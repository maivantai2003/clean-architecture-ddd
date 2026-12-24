using Ai.Application.Abstractions.Persistence;
using Ai.Application.Abstractions.Security;
using Ai.Application.Common.Results;
using Ai.Domain.Messages;
using MediatR;

namespace Ai.Application.Features.Conversations.Queries;

public sealed class GetConversationHistoryQueryHandler(
    IConversationRepository conversations,
    IChatMessageRepository messages,
    ICurrentUser currentUser)
    : IRequestHandler<GetConversationHistoryQuery, Result<ConversationHistoryResponse>>
{
    public async Task<Result<ConversationHistoryResponse>> Handle(
        GetConversationHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var conversation = await conversations.GetByIdAsync(
            request.ConversationId,
            cancellationToken);

        if (conversation is null ||
            conversation.UserId != currentUser.UserId ||
            conversation.TenantId != currentUser.TenantId)
        {
            return Result<ConversationHistoryResponse>.Failure(
                new Error("conversation.not_found", "Không tìm thấy hội thoại."));
        }

        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var result = await messages.GetPageAsync(
            conversation.Id,
            (page - 1) * pageSize,
            pageSize,
            cancellationToken);

        return Result<ConversationHistoryResponse>.Success(
            new ConversationHistoryResponse(
                conversation.Id,
                result.Select(message => new MessageItem(
                    message.Id,
                    message.Role.ToString().ToLowerInvariant(),
                    message.Content?.Value,
                    message.CreatedAt)).ToList(),
                page,
                pageSize));
    }
}
