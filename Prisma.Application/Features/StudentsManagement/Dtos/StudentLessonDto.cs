namespace Prisma.Application.Features.StudentsManagement.Dtos;

public sealed record StudentLessonDto(
    int Id,
    string Title,
    string Method,
    string GrantedBy,
    string Status,
    int Progress,
    string StatusColor,
    string ProgressColor
);
