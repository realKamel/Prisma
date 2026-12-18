using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.StudentsManagement.Dtos;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentLessons;

public sealed record GetStudentLessonsQuery(Guid StudentId) : IQuery<List<StudentLessonDto>>;
