using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.EnrollmentAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.StudentsManagement.Commands.RevokeLesson;

public class RevokeLessonCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : ICommandHandler<RevokeLessonCommand, Result>
{
    public async Task<Result> Handle(
        RevokeLessonCommand request,
        CancellationToken cancellationToken
    )
    {
        var enrollmentRepo = unitOfWork.GetOrCreateRepository<Enrollment, int>();

        // IgnoreQueryFilters in spec so we can find even previously soft-deleted rows
        var enrollment = await enrollmentRepo.FirstOrDefaultAsync(
            new EnrollmentByStudentAndLessonSpec(request.StudentId, request.LessonId),
            cancellationToken
        );

        if (enrollment is null)
            return Result.NotFound(
                $"Enrollment with id '{request.StudentId}-{request.LessonId}' was not found"
            );

        enrollmentRepo.Update(enrollment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.SuccessWithMessage("Lesson access revoked successfully.");
    }
}
