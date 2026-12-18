using Ardalis.Result;
using Microsoft.AspNetCore.Http;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Lessons.Commands.UpdateLesson;

public sealed record UpdateLessonDetailsCommand(
    int Id,
    string Title,
    string? Description,
    decimal Price,
    int? PrerequisiteLessonId,
    IList<ChapterCommandDto> Chapters,
    bool AssignmentEnabled,
    IFormFile? AssignmentFile,
    DateTimeOffset? AssignmentDueDate,
    bool IsPublished,
    IList<int> AcademicYearIds,
    IList<string> Outcomes,
    IFormFile? ImageFile,
    long ValidityDurationInSeconds,
    string Currency = "EGP"
) : ICommand<Result<UpdateLessonResponse>>;

public sealed record UpdateLessonResponse(IList<NewSectionResult> NewSections);

public sealed record NewSectionResult(int SectionId, int ChapterIndex);

public sealed record ChapterCommandDto(
    string Name,
    string? VideoFileName,
    double VideoDurationSeconds
);
