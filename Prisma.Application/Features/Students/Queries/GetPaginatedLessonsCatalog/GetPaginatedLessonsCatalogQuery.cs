using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;

namespace Prisma.Application.Features.Students.Queries.GetPaginatedLessonsCatalog;

public sealed record GetPaginatedLessonsCatalogQuery(PaginationParams PaginationParams)
    : IQuery<Result<PagedList<LessonCatalogDto>>>;
