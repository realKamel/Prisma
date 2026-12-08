using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Lessons.Queries.GetLessonEditorDetails;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonFormOptions;

public sealed record GetLessonFormOptionsQuery : IQuery<Result<LessonFormOptionsResponseDto>>;

public sealed record LessonFormOptionsResponseDto(ICollection<LessonDto> PrerequisitesOptions);

public sealed record LessonFormOptionsResponseDtoV2(
    ICollection<LessonDto> PrerequisitesOptions,
    ICollection<AcademicYearResponseDto> AllAcademicYearsOptions
);
