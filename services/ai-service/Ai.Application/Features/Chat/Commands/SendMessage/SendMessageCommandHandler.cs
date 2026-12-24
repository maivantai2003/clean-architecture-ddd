using Ai.Application.Abstractions.AI;
using Ai.Application.Abstractions.Knowledge;
using Ai.Application.Abstractions.Persistence;
using Ai.Application.Abstractions.Security;
using Ai.Application.Common.Results;
using Ai.Domain.Conversations;
using Ai.Domain.Messages;
using Ai.Domain.Messages.ValueObjects;
using MediatR;

namespace Ai.Application.Features.Chat.Commands.SendMessage;

public sealed class SendMessageCommandHandler(
    IConversationRepository conversations,
    IChatMessageRepository messages,
    IKnowledgeBaseRepository knowledgeBases,
    IKnowledgeSearchService knowledgeSearch,
    IChatCompletionService chatCompletion,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
    : IRequestHandler<SendMessageCommand, Result<ChatResponse>>
{
    private const int MaxPromptLength = 12_000;

    public async Task<Result<ChatResponse>> Handle(
        SendMessageCommand request,
        CancellationToken cancellationToken)
    {
        var content = MessageContent.Create(request.Content).Value;
        if (content.Length > MaxPromptLength)
        {
            return Result<ChatResponse>.Failure(
                new Error("message.too_long", "Nội dung tin nhắn vượt quá 12000 ký tự."));
        }

        var conversation = await conversations.GetByIdAsync(
            request.ConversationId,
            cancellationToken);

        if (conversation is null ||
            conversation.UserId != currentUser.UserId ||
            conversation.TenantId != currentUser.TenantId)
        {
            return Result<ChatResponse>.Failure(
                new Error("conversation.not_found", "Không tìm thấy hội thoại."));
        }

        conversation.EnsureActive();

        IReadOnlyList<RetrievedChunk> retrieved = [];
        if (request.KnowledgeBaseId is Guid knowledgeBaseId)
        {
            var knowledgeBase = await knowledgeBases.GetByOwnerAsync(
                knowledgeBaseId,
                currentUser.UserId,
                currentUser.TenantId,
                cancellationToken);

            if (knowledgeBase is null || !knowledgeBase.IsActive)
            {
                return Result<ChatResponse>.Failure(
                    new Error("knowledge_base.not_found", "Không tìm thấy kho tri thức."));
            }

            retrieved = await knowledgeSearch.SearchAsync(
                new KnowledgeSearchRequest(
                    currentUser.UserId,
                    currentUser.TenantId,
                    knowledgeBaseId,
                    content,
                    5),
                cancellationToken);
        }

        var recentMessages = await messages.GetRecentAsync(
            conversation.Id,
            20,
            cancellationToken);

        var prompt = retrieved.Count == 0
            ? null
            : "Chỉ sử dụng ngữ cảnh sau khi có liên quan. Nếu không đủ thông tin, hãy nói rõ điều đó.\n\n" +
              string.Join(
                  "\n\n",
                  retrieved.Select((source, index) =>
                      $"[Nguồn {index + 1}: {source.SourceName}]\n{source.Text}"));

        var previousTurns = new List<ChatTurn>();
        var historyBudget = MaxPromptLength;
        foreach (var message in recentMessages.Reverse())
        {
            if (message.Status != MessageStatus.Completed ||
                message.Content is null ||
                historyBudget == 0)
            {
                continue;
            }

            var messageContent = message.Content.Value;
            if (messageContent.Length > historyBudget)
            {
                messageContent = messageContent[^historyBudget..];
            }

            previousTurns.Add(new ChatTurn(
                message.Role == MessageRole.User ? "user" : "assistant",
                messageContent));
            historyBudget -= messageContent.Length;
        }

        previousTurns.Reverse();
        var turns = previousTurns
            .Append(new ChatTurn("user", content))
            .ToList();

        var completion = await chatCompletion.CompleteAsync(
            new ChatCompletionRequest(turns, prompt),
            cancellationToken);

        var userMessage = ChatMessage.CreateUserMessage(
            conversation.Id,
            content);
        var assistantMessage = ChatMessage.CreateAssistantMessage(conversation.Id);
        assistantMessage.Complete(completion.Content);
        conversation.RecordActivity();

        await messages.AddAsync(userMessage, cancellationToken);
        await messages.AddAsync(assistantMessage, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ChatResponse>.Success(
            new ChatResponse(
                userMessage.Id,
                assistantMessage.Id,
                completion.Content,
                retrieved
                    .Select(source => new SourceReference(
                        source.DocumentId,
                        source.SourceName))
                    .Distinct()
                    .ToList()));
    }
}
