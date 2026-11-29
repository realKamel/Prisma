using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Chats.Dtos;
using Prisma.Domain.Repositories;

namespace Prisma.Application.Features.Chats.Queries.GetConversationMessages;

internal sealed class GetConversationMessagesQueryHandler(
    ICurrentUserService currentUserService,
    IConversationRepository conversationRepository
)
    : IQueryHandler<
        GetConversationMessagesQuery,
        Result<CursorPagedList<ChatMessageDto, DateTimeOffset?>>
    >
{
    public async Task<Result<CursorPagedList<ChatMessageDto, DateTimeOffset?>>> Handle(
        GetConversationMessagesQuery request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Result.Unauthorized();
        }

        var isMember = await conversationRepository.IsMemberAsync(
            request.ConversationId,
            userId.Value,
            cancellationToken
        );

        if (!isMember)
        {
            return Result.Forbidden("You are not a member of this conversation.");
        }

        var page = await conversationRepository.GetMessagesPageAsync(
            request.ConversationId,
            request.Before,
            take: request.PageSize + 1,
            cancellationToken
        );

        var hasMore = page.Count > request.PageSize;

        var items = page.Take(request.PageSize)
            .Select(message => new ChatMessageDto(
                message.Id,
                message.ConversationId,
                message.SenderId,
                message.Content,
                message.SentAt
            ))
            .ToList();

        var nextCursor = hasMore && items.Count > 0 ? items[^1].SentAt : (DateTimeOffset?)null;

        return Result.Success(
            new CursorPagedList<ChatMessageDto, DateTimeOffset?>(items, nextCursor)
        );
    }
}
