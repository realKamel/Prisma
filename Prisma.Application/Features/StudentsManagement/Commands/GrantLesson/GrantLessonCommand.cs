using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.StudentsManagement.Commands.GrantLesson;

public sealed record GrantLessonCommand(
    Guid StudentId,
    int LessonId,
    int ValidityDays,
    string? Note
) : ICommand<Result>;
