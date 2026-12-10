using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.StudentsManagement.Dtos;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentActivities;

public sealed record GetStudentActivitiesQuery(Guid StudentId) : IQuery<List<StudentActivityDto>>;
