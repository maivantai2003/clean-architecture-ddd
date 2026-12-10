using Ai.Application.Abstractions.Persistence;
using Ai.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace Ai.Infrastructure.Persistence.Repositories;

public sealed class DocumentRepository(AIServiceDbContext dbContext)
    : IDocumentRepository
{
    public Task<Document?> GetByIdAsync(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        return dbContext.Documents
            .SingleOrDefaultAsync(
                document => document.Id == documentId,
                cancellationToken);
    }

    public async Task AddAsync(
        Document document,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        await dbContext.Documents.AddAsync(document, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
