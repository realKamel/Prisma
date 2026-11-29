using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Chats.Dtos;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Repositories;

namespace Prisma.Application.Features.Chats.Commands.SendMessage;

internal sealed class SendMessageCommandHandler(
    ICurrentUserService currentUserService,
    IConversationRepository conversationRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<SendMessageCommand, Result<ChatMessageDto>>
{
    public async Task<Result<ChatMessageDto>> Handle(
        SendMessageCommand request,
        CancellationToken cancellationToken
    )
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

        var messageResult = conversation.AddMessage(
            userId.Value,
            request.Content,
            clientMessageId: request.ClientMessageId
        );

        if (!messageResult.IsSuccess)
        {
            return Result.Invalid(messageResult.ValidationErrors);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new ChatMessageDto(
            Id: messageResult.Value.Id,
            ConversationId: messageResult.Value.ConversationId,
            SenderId: messageResult.Value.SenderId,
            Content: messageResult.Value.Content,
            SentAt: messageResult.Value.SentAt
        );

        return Result.Success(dto);
    }
}
