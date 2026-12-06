using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.TeacherOnboarding.Queries.TeacherOnboardingStatus;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Application.Features.TeacherOnboarding.Queries.GetAllTeacherOnboardingStatus;

internal sealed class GetAllTeacherOnboardingStatusQueryHandler(IReadonlyAppDbContext appDbContext)
    : IQueryHandler<
        GetAllTeacherOnboardingStatusQuery,
        Result<PagedList<TeacherOnboardingStatusResponse>>
    >
{
    public async Task<Result<PagedList<TeacherOnboardingStatusResponse>>> Handle(
        GetAllTeacherOnboardingStatusQuery request,
        CancellationToken cancellationToken
    )
    {
        var teachers = appDbContext.Entity<Teacher, Guid>();
        var videoLibraries = appDbContext.Entity<VideoLibrary, int>();
        var objectStorages = appDbContext.Entity<ObjectStorage, Guid>();

        var query =
            from teacher in teachers
            join videoLibrary in videoLibraries on teacher.Id equals videoLibrary.TeacherId
            join storage in objectStorages on teacher.Id equals storage.TeacherId
            select new
            {
                TeacherId = teacher.Id,
                teacher.FullName,
                teacher.EmailAddress,
                VideoLibraryStatus = videoLibrary.Status,
                StorageStatus = storage.Status,
            };

        if (!string.IsNullOrWhiteSpace(request.SearchKeyWord))
        {
            var keyword = request.SearchKeyWord.Trim();

            query = query.Where(x => x.EmailAddress.Equals(keyword) || x.FullName.Equals(keyword));
        }

        var count = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.FullName)
            .Skip((request.PaginationParams.PageNumber - 1) * request.PaginationParams.PageSize)
            .Take(request.PaginationParams.PageSize)
            .Select(x => new TeacherOnboardingStatusResponse(
                x.TeacherId,
                x.FullName,
                x.VideoLibraryStatus,
                x.StorageStatus
            ))
            .ToListAsync(cancellationToken);

        return new PagedList<TeacherOnboardingStatusResponse>(
            items,
            count,
            request.PaginationParams
        );
    }
}
