using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Repositories;

namespace Prisma.Application.Features.Chats.Commands.MarkAsRead;

internal sealed class MarkAsReadCommandHandler(
    ICurrentUserService currentUserService,
    IConversationRepository conversationRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider
) : ICommandHandler<MarkAsReadCommand, Result>
{
    public async Task<Result> Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Result.Unauthorized();
        }

        var conversation = await conversationRepository.GetByIdAsync(
            request.ConversationId,
            cancellationToken
        );

        if (conversation is null)
        {
            return Result.NotFound($"Conversation '{request.ConversationId}' was not found.");
        }

        var message = await conversationRepository.GetMessageAsync(
            request.ConversationId,
            request.LastMessageId,
            cancellationToken
        );

        if (message is null)
        {
            return Result.NotFound(
                $"Message '{request.LastMessageId}' was not found in the conversation."
            );
        }

        var readResult = conversation.MarkAsRead(
            userId.Value,
            message.Id,
            message.SentAt,
            readAt: timeProvider.GetUtcNow()
        );

        if (!readResult.IsSuccess)
        {
            return readResult.Map();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
