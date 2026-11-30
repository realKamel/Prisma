using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Teachers;

namespace Prisma.Application.Features.Teachers.Commands.SuspendTeacher;

internal sealed class SuspendTeacherCommandHandler(IUnitOfWork unitOfWork)
    : ICommandHandler<SuspendTeacherCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(
        SuspendTeacherCommand request,
        CancellationToken cancellationToken
    )
    {
        var teacherRepo = unitOfWork.GetOrCreateRepository<Teacher, Guid>();
        var spec = new TeacherByIdSpecification(request.TeacherId);

        var teacher = await teacherRepo.FirstOrDefaultAsync(spec, cancellationToken);

        if (teacher is null)
        {
            return Result.NotFound($"المعلم برقم {request.TeacherId} غير موجود");
        }

        teacher.Status = TeacherStatus.Suspended;
        teacher.SuspensionReason = request.Reason;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
}
