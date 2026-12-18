using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.ActivityLogs.Queries.GetAdminActivities;

public sealed record GetAdminActivitiesQuery : IQuery<Result<List<AdminActivityDto>>>;

public sealed record AdminActivityDto(
    string Id,
    string Type,
    string EntityId,
    string Details,
    string MetaInfo,
    DateTimeOffset ActivityDate
);
