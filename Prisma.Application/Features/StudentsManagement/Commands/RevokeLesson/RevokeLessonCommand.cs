using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.StudentsManagement.Commands.RevokeLesson;

public sealed record RevokeLessonCommand(Guid StudentId, int LessonId) : ICommand<Result>;
