using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Chats.Dtos;

namespace Prisma.Application.Features.Chats.Queries.GetConversationMessages;

/// <param name="Before">
/// Timestamp cursor. When supplied, only messages older than this instant are returned.
/// </param>
public sealed record GetConversationMessagesQuery(
    Guid ConversationId,
    DateTimeOffset? Before = null,
    int PageSize = 30
) : IQuery<Result<CursorPagedList<ChatMessageDto, DateTimeOffset?>>>;
