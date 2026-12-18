namespace Prisma.Infrastructure.ExternalServices.Jev.DTOs;

internal sealed record SystemOneResponse(
    string Model,
    Dictionary<string, SystemOneScoreAnswer> Answers,
    SystemOneUsage Usage
);
