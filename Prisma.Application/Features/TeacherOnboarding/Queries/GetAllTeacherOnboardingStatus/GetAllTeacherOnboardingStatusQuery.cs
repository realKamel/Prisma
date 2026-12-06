using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.TeacherOnboarding.Queries.TeacherOnboardingStatus;

namespace Prisma.Application.Features.TeacherOnboarding.Queries.GetAllTeacherOnboardingStatus;

public sealed record GetAllTeacherOnboardingStatusQuery(
    string? SearchKeyWord,
    PaginationParams PaginationParams
) : IQuery<Result<PagedList<TeacherOnboardingStatusResponse>>>;
