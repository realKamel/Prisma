using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Chatting;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Features.Chats;
using Prisma.Application.Features.Chats.Dtos;
using Prisma.Domain.Aggregates.ChatAggregate;

namespace Prisma.Infrastructure.Chatting;

/// <summary>
/// SignalR bridge. Generic over the concrete hub type so the hub itself stays in the
/// presentation layer while this transport adapter remains in the infrastructure layer.
/// </summary>
public sealed class ChatHubService<THub>(
    IHubContext<THub, IChatHubClient> hubContext,
    IReadonlyAppDbContext dbContext,
    TimeProvider timeProvider
) : IChatHubService
    where THub : Hub<IChatHubClient>
{
    public Task BroadcastMessageAsync(
        ChatMessageDto message,
        CancellationToken cancellationToken = default
    )
    {
        return hubContext
            .Clients.Group(ChatGroups.Conversation(message.ConversationId))
            .ReceiveMessage(message);
    }

    public Task BroadcastReadReceiptAsync(
        MessageReadReceiptDto receipt,
        CancellationToken cancellationToken = default
    )
    {
        return hubContext
            .Clients.Group(ChatGroups.Conversation(receipt.ConversationId))
            .MessageRead(receipt);
    }

    public Task SendUnreadCountAsync(
        Guid userId,
        UnreadCountDto update,
        CancellationToken cancellationToken = default
    )
    {
        return hubContext.Clients.User(userId.ToString()).UnreadCountUpdated(update);
    }

    public async Task BroadcastPresenceAsync(
        Guid userId,
        bool isOnline,
        CancellationToken cancellationToken = default
    )
    {
        var conversationIds = await dbContext
            .Entity<ConversationMember, Guid>()
            .Where(member => member.UserId == userId)
            .Select(member => member.ConversationId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var presence = new PresenceChangedDto(
            userId,
            isOnline,
            OccurredAt: timeProvider.GetUtcNow()
        );

        await Task.WhenAll(
            conversationIds.Select(conversationId =>
                hubContext
                    .Clients.Group(ChatGroups.Conversation(conversationId))
                    .UserPresenceChanged(presence)
            )
        );
    }
}
