using Ardalis.Result;
using MediatR;
using Prisma.Domain.Enums;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonStatus;

public sealed record GetLessonStatusQuery(Guid LessonId) : IRequest<Result<LessonStatusResponse>>;

public sealed record LessonStatusResponse(EnrollmentStatus Status);
