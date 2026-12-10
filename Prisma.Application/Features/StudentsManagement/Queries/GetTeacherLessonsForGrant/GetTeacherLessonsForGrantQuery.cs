using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.StudentsManagement.Dtos;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetTeacherLessonsForGrant;

public sealed record GetTeacherLessonsForGrantQuery : IQuery<List<LessonForGrantDto>>;
