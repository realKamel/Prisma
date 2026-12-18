namespace Prisma.Infrastructure.ExternalServices.Jev;

public sealed class DecisionModelOptions
{
    public const string SectionName = "DecisionModelSettings";

    public Uri BaseUrl { get; init; } = null!;

    public string ApiToken { get; init; } = null!;
    public string Model { get; init; } = null!;
}
