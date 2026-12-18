namespace Prisma.Infrastructure.ExternalServices.Jev.DTOs;

internal sealed record SystemOneRequest(
    string Model,
    object State,
    Dictionary<string, SystemOneQuestion> Questions
);
