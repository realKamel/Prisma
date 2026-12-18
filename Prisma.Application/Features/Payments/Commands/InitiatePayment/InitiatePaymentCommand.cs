using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Enums;

namespace Prisma.Application.Features.Payments.Commands.InitiatePayment;

public sealed record InitiatePaymentCommand(
    int AmountCents,
    string Email,
    string FirstName,
    string LastName,
    PaymentMethod Method,
    Guid StudentId,
    int LessonId,
    string Currency = "EGP"
) : ICommand<InitiatePaymentResult>;

public sealed record InitiatePaymentResult(string ClientSecret, string PublicKey);
