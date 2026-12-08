using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonMaterials;

internal sealed class GetLessonMaterialsQueryHandler(
    IReadonlyAppDbContext appDbContext,
    ICurrentUserService currentUserService,
    IStorageService storageService
) : IRequestHandler<GetLessonMaterialsQuery, Result<List<GetLessonMaterialsQueryResponse>>>
{
    public async Task<Result<List<GetLessonMaterialsQueryResponse>>> Handle(
        GetLessonMaterialsQuery request,
        CancellationToken cancellationToken
    )
    {
        var studentId = currentUserService.UserId;

        if (studentId is null)
            return Result.Unauthorized();

        var lesson = await appDbContext
            .Entity<Lesson, int>()
            .Where(l => l.PublicId == request.Id)
            .Select(l => new
            {
                IsEnrolled = l.Enrollments.Any(e => e.StudentId == studentId),
                Materials = l
                    .LessonMaterials.Select(m => new PlayerMaterialProjection
                    {
                        Title = m.FileObject.FileName,
                        ObjectKey = m.FileObject.ObjectKey,
                        Type = m.FileObject.ContentType,
                    })
                    .ToList(),
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lesson is null)
            return Result.NotFound($"Lesson with id '{request.Id}' was not found");

        if (!lesson.IsEnrolled)
            return Result.Forbidden("You are not enrolled in this lesson.");

        var materials = new List<GetLessonMaterialsQueryResponse>(lesson.Materials.Count);

        foreach (var material in lesson.Materials)
        {
            materials.Add(
                new GetLessonMaterialsQueryResponse
                {
                    Title = material.Title ?? string.Empty,
                    Type = material.Type,
                    DownloadUrl = string.IsNullOrWhiteSpace(material.ObjectKey)
                        ? string.Empty
                        : await storageService.GetDownloadUrlAsync(material.ObjectKey),
                }
            );
        }

        return materials;
    }
}
