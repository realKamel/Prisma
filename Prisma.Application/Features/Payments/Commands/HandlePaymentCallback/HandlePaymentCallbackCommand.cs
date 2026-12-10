using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Payments.Commands.HandlePaymentCallback;

public sealed record HandlePaymentCallbackCommand(
    string OrderId,
    bool Success,
    string TransactionId
) : ICommand;
