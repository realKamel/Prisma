using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Webhooks.Bunny.Commands.ProcessBunnyWebhook;

public sealed record ProcessBunnyWebhookCommand : ICommand<Result>
{
    public long VideoLibraryId { get; init; }

    public Guid VideoGuid { get; init; }

    public VideoWebhookStatus Status { get; init; }

    public Guid EventId { get; init; }

    public DateTimeOffset Timestamp { get; init; }
    public string? Reason { get; init; }
};
