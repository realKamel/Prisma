using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.Constants;
using Prisma.Application.Features.AcademicYears.Dtos;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.AcademicYearTeacher;

namespace Prisma.Application.Features.AcademicYearTeacher.Queries.GetAllAcademicYearTeacher;

internal sealed class GetAllAcademicYearTeacherQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : IQueryHandler<GetAllAcademicYearTeacherQuery, Result<List<AcademicYearOptionDto>>>
{
    public async Task<Result<List<AcademicYearOptionDto>>> Handle(
        GetAllAcademicYearTeacherQuery request,
        CancellationToken cancellationToken
    )
    {
        if (!currentUserService.IsAuthenticated || !currentUserService.UserId.HasValue)
        {
            return Result.Unauthorized();
        }

        Guid teacherId = Guid.Empty;

        if (currentUserService.Role == AppRoles.Teacher)
        {
            teacherId = currentUserService.UserId.Value;
        }
        else if (currentUserService.Role == AppRoles.Assistant)
        {
            teacherId = currentUserService.WorkspaceId.Value;
        }

        var repo = unitOfWork.GetOrCreateRepository<
            Prisma.Domain.Entities.LessonAggregate.AcademicYearTeacher,
            int
        >();

        var years = await repo.ListAsync(
            new AcademicYearTeacherWithProjection<AcademicYearOptionDto>(
                teacherId,
                a => new AcademicYearOptionDto
                {
                    Id = a.AcademicYearId,
                    Name = a.AcademicYear.Title,
                }
            ),
            cancellationToken
        );

        return years.ToList();
    }
}
