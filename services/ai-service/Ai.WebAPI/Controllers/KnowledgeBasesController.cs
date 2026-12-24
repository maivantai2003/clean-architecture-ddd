using Ai.Application.Features.Documents.Commands;
using Ai.Application.Features.KnowledgeBases.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ai.WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/knowledge-bases")]
public sealed class KnowledgeBasesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreateKnowledgeBaseResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateKnowledgeBaseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateKnowledgeBaseCommand(request.Name, request.Description),
            cancellationToken);

        return result.IsSuccess
            ? Created($"/api/knowledge-bases/{result.Value!.Id}", result.Value)
            : BadRequest(result.Error);
    }

    [HttpPost("{knowledgeBaseId:guid}/documents")]
    [RequestSizeLimit(16 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<UploadDocumentResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> UploadDocument(
        Guid knowledgeBaseId,
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return BadRequest(new { error = "A PDF file is required." });
        }

        await using var content = file.OpenReadStream();
        var result = await sender.Send(
            new UploadDocumentCommand(
                knowledgeBaseId,
                file.FileName,
                file.ContentType,
                file.Length,
                content),
            cancellationToken);

        if (result.IsSuccess)
        {
            return StatusCode(StatusCodes.Status201Created, result.Value);
        }

        return result.Error?.Code == "knowledge_base.not_found"
            ? NotFound(result.Error)
            : BadRequest(result.Error);
    }
}

public sealed record CreateKnowledgeBaseRequest(
    string Name,
    string? Description = null);
