using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Students.Queries.GetPaginatedLessonsCatalog;

namespace Prisma.Application.Features.Students.Queries.GetPaginatedTeacherLessonsCatalog;

public record GetPaginatedTeacherLessonsQuery(
    Guid TeacherId,
    string? Keyword,
    PaginationParams Pagination
) : IQuery<Result<PagedList<LessonCatalogDto>>>;
