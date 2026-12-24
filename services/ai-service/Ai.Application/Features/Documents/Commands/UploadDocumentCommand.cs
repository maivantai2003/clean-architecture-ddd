using Ai.Application.Common.Results;
using MediatR;

namespace Ai.Application.Features.Documents.Commands;

public sealed record UploadDocumentCommand(
    Guid KnowledgeBaseId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    Stream Content) : IRequest<Result<UploadDocumentResponse>>;

public sealed record UploadDocumentResponse(
    Guid DocumentId,
    string FileName,
    string Status);
