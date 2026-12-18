using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Chats.Dtos;

namespace Prisma.Application.Features.Chats.Commands.SendMessage;

public sealed record SendMessageCommand(
    Guid ConversationId,
    string Content,
    Guid? ClientMessageId = null
) : ICommand<Result<ChatMessageDto>>;
