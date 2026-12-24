using Ai.Application.Features.Chat.Commands.SendMessage;
using Ai.Application.Features.Conversations.Commands;
using Ai.Application.Features.Conversations.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ai.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations")]
public sealed class ConversationsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreateConversationResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateConversationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateConversationCommand(request.Title),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return Created(
            $"/api/conversations/{result.Value!.ConversationId}/messages",
            result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetUserConversationsQuery(page, pageSize),
            cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("{conversationId:guid}/messages")]
    public async Task<IActionResult> GetHistory(
        Guid conversationId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetConversationHistoryQuery(conversationId, page, pageSize),
            cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(result.Error);
    }

    [HttpPost("{conversationId:guid}/messages")]
    public async Task<IActionResult> SendMessage(
        Guid conversationId,
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new SendMessageCommand(
                conversationId,
                request.Content,
                request.KnowledgeBaseId),
            cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return result.Error?.Code == "conversation.not_found" ||
               result.Error?.Code == "knowledge_base.not_found"
            ? NotFound(result.Error)
            : BadRequest(result.Error);
    }
}

public sealed record CreateConversationRequest(string Title);

public sealed record SendMessageRequest(
    string Content,
    Guid? KnowledgeBaseId = null);
