using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherStats;

public sealed record GetTeacherStatsQuery() : IQuery<TeacherStatsDto>;

public sealed record TeacherStatsDto(
    int TotalTeachers,
    int NewTeachersThisMonth,
    int ActiveTeachers,
    decimal MonthRevenue,
    double RevenueChangePercent,
    int TotalStudents
);
