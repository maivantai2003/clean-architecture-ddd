using Ai.Application.Abstractions.AI;
using Ai.Application.Abstractions.Documents;
using Ai.Application.Abstractions.Knowledge;
using Ai.Application.Abstractions.Persistence;
using Ai.Application.Abstractions.Security;
using Ai.Application.Abstractions.Storage;
using Ai.Application.Common.Results;
using Ai.Domain.Documents;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Ai.Application.Features.Documents.Commands;

public sealed class UploadDocumentCommandHandler(
    IKnowledgeBaseRepository knowledgeBases,
    IDocumentRepository documents,
    IUnitOfWork unitOfWork,
    IDocumentTextExtractor textExtractor,
    ITextChunker chunker,
    IEmbeddingService embeddings,
    IVectorStore vectorStore,
    IFileStorage fileStorage,
    ICurrentUser currentUser,
    ILogger<UploadDocumentCommandHandler> logger)
    : IRequestHandler<UploadDocumentCommand, Result<UploadDocumentResponse>>
{
    private const long MaxFileSizeBytes = 15 * 1024 * 1024;

    public async Task<Result<UploadDocumentResponse>> Handle(
        UploadDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(request.FileName.Replace('\\', '/'));
        if (request.FileSizeBytes is <= 0 or > MaxFileSizeBytes ||
            !string.Equals(
                Path.GetExtension(fileName),
                ".pdf",
                StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(
                request.ContentType,
                "application/pdf",
                StringComparison.OrdinalIgnoreCase))
        {
            return Result<UploadDocumentResponse>.Failure(
                new Error(
                    "document.invalid_file",
                    "Chỉ chấp nhận PDF có kích thước tối đa 15 MB."));
        }

        var knowledgeBase = await knowledgeBases.GetByOwnerAsync(
            request.KnowledgeBaseId,
            currentUser.UserId,
            currentUser.TenantId,
            cancellationToken);

        if (knowledgeBase is null || !knowledgeBase.IsActive)
        {
            return Result<UploadDocumentResponse>.Failure(
                new Error("knowledge_base.not_found", "Không tìm thấy kho tri thức."));
        }

        var text = await textExtractor.ExtractTextAsync(
            request.Content,
            cancellationToken);
        var chunks = chunker.Chunk(text);
        if (chunks.Count == 0)
        {
            return Result<UploadDocumentResponse>.Failure(
                new Error("document.empty", "PDF không có nội dung văn bản có thể lập chỉ mục."));
        }

        var vectors = await embeddings.CreateEmbeddingsAsync(
            chunks,
            cancellationToken);
        if (vectors.Count != chunks.Count)
        {
            throw new InvalidOperationException(
                "Số lượng vector không khớp số đoạn tài liệu.");
        }

        if (request.Content.CanSeek)
        {
            request.Content.Position = 0;
        }
        var storedFile = await fileStorage.UploadAsync(
            request.Content,
            fileName,
            request.ContentType,
            cancellationToken);

        var document = Document.Create(
            knowledgeBase.Id,
            currentUser.UserId,
            fileName,
            request.ContentType,
            request.FileSizeBytes,
            storedFile.Key);
        document.StartProcessing();
        await documents.AddAsync(document, cancellationToken);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            try
            {
                await fileStorage.DeleteAsync(storedFile.Key, CancellationToken.None);
            }
            catch (Exception cleanupException)
            {
                logger.LogError(
                    cleanupException,
                    "Could not remove the uploaded file for failed document {DocumentId}",
                    document.Id);
            }

            throw;
        }

        var records = chunks.Select((chunk, index) => new VectorRecord(
            $"{document.Id:N}:{index}",
            document.Id,
            knowledgeBase.Id,
            currentUser.UserId,
            currentUser.TenantId,
            chunk,
            fileName,
            vectors[index])).ToList();

        try
        {
            await vectorStore.UpsertAsync(records, cancellationToken);
        }
        catch
        {
            document.MarkFailed("indexing_failed");
            try
            {
                await unitOfWork.SaveChangesAsync(CancellationToken.None);
            }
            catch (Exception persistenceException)
            {
                logger.LogError(
                    persistenceException,
                    "Could not persist failed indexing state for document {DocumentId}",
                    document.Id);
            }

            throw;
        }

        document.MarkIndexed();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UploadDocumentResponse>.Success(
            new UploadDocumentResponse(
                document.Id,
                document.FileName,
                document.Status.ToString()));
    }
}
