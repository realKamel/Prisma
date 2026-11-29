namespace Prisma.API.Features.Chats.Requests;

public sealed record SendMessageRequest(string Content, Guid? ClientMessageId = null);