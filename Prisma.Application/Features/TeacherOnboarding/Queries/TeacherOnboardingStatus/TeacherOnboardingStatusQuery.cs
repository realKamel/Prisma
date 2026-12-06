using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.ValueObjects.UserDomain;

namespace Prisma.Application.Features.TeacherOnboarding.Queries.TeacherOnboardingStatus;

public sealed record GetAllTeacherOnboardingStatusQuery(PaginationParams PaginationParams)
    : IQuery<Result<PagedList<TeacherOnboardingStatusResponse>>>;

public sealed record TeacherOnboardingStatusQuery(Guid TeacherId)
    : IQuery<Result<TeacherOnboardingStatusResponse>>;

public sealed record TeacherOnboardingStatusResponse(
    Guid Id,
    FullName FullName,
    VideoLibraryStatus VideoLibraryStatus,
    StorageStatus StorageStatus
);
