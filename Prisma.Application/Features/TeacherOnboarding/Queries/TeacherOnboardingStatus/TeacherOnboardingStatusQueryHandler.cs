using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Application.Features.TeacherOnboarding.Queries.TeacherOnboardingStatus;

internal sealed class TeacherOnboardingStatusQueryHandler(IReadonlyAppDbContext appDbContext)
    : IQueryHandler<TeacherOnboardingStatusQuery, Result<TeacherOnboardingStatusResponse>>
{
    public async Task<Result<TeacherOnboardingStatusResponse>> Handle(
        TeacherOnboardingStatusQuery request,
        CancellationToken cancellationToken
    )
    {
        var teachers = appDbContext.Entity<Teacher, Guid>();
        var videoLibraries = appDbContext.Entity<VideoLibrary, int>();
        var objectStorages = appDbContext.Entity<ObjectStorage, Guid>();

        var result = await (
            from teacher in teachers
            join videoLibrary in videoLibraries on teacher.Id equals videoLibrary.TeacherId
            join storage in objectStorages on teacher.Id equals storage.TeacherId
            where teacher.Id == request.TeacherId
            select new TeacherOnboardingStatusResponse(
                teacher.Id,
                teacher.FullName,
                videoLibrary.Status,
                storage.Status
            )
        ).FirstOrDefaultAsync(cancellationToken);

        if (result is null)
            return Result.NotFound();

        return result;
    }
}
