using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.StudentsManagement.Dtos;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentStats;

public sealed record GetStudentStatsQuery(Guid StudentId) : IQuery<StudentStatsDto>;
