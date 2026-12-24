using Ai.Application.Abstractions.Persistence;
using Ai.Application.Abstractions.Security;
using Ai.Application.Common.Results;
using Ai.Domain.KnowledgeBases;
using MediatR;

namespace Ai.Application.Features.KnowledgeBases.Commands;

public sealed class CreateKnowledgeBaseCommandHandler(
    IKnowledgeBaseRepository knowledgeBases,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
    : IRequestHandler<CreateKnowledgeBaseCommand, Result<CreateKnowledgeBaseResponse>>
{
    public async Task<Result<CreateKnowledgeBaseResponse>> Handle(
        CreateKnowledgeBaseCommand request,
        CancellationToken cancellationToken)
    {
        var knowledgeBase = KnowledgeBase.Create(
            currentUser.UserId,
            request.Name,
            request.Description,
            currentUser.TenantId);

        await knowledgeBases.AddAsync(knowledgeBase, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateKnowledgeBaseResponse>.Success(
            new CreateKnowledgeBaseResponse(
                knowledgeBase.Id,
                knowledgeBase.Name,
                knowledgeBase.Description,
                knowledgeBase.CreatedAt));
    }
}
