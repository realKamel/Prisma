namespace Prisma.API.Features.StudentsManagement.Requests;

public sealed record GrantLessonRequest(
    Guid StudentId,
    int LessonId,
    int ValidityDays,
    string? Note
);
