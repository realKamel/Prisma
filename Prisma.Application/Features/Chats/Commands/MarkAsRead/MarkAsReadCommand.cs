using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Chats.Commands.MarkAsRead;

public sealed record MarkAsReadCommand(Guid ConversationId, Guid LastMessageId) : ICommand<Result>;
