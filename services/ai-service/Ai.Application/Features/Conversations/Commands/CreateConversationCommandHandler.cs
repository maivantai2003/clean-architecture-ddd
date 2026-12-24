using Ai.Application.Abstractions.Persistence;
using Ai.Application.Abstractions.Security;
using Ai.Application.Common.Results;
using Ai.Domain.Conversations;
using MediatR;
namespace Ai.Application.Features.Conversations.Commands
{
    public sealed class CreateConversationCommandHandler
    : IRequestHandler<CreateConversationCommand,Result<CreateConversationResponse>>
    {
        private readonly IConversationRepository _repository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public CreateConversationCommandHandler(
            IConversationRepository repository,
            ICurrentUser currentUser,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CreateConversationResponse>> Handle(
            CreateConversationCommand request,CancellationToken cancellationToken)
        {
            var conversation = Conversation.Create(userId: _currentUser.UserId,title: request.Title,
                tenantId: _currentUser.TenantId);

            await _repository.AddAsync(conversation,cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<CreateConversationResponse>.Success(
                new CreateConversationResponse(conversation.Id,conversation.Title,conversation.CreatedAt));
        }
    }
}
