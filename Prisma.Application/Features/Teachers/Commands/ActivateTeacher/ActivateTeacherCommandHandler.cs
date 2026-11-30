using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Teachers;

namespace Prisma.Application.Features.Teachers.Commands.ActivateTeacher;

public class ActivateTeacherCommandHandler(IUnitOfWork unitOfWork)
    : ICommandHandler<ActivateTeacherCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(
        ActivateTeacherCommand request,
        CancellationToken cancellationToken
    )
    {
        var teacherRepo = unitOfWork.GetOrCreateRepository<Teacher, Guid>();
        var spec = new TeacherByIdSpecification(request.TeacherId);

        var teacher = await teacherRepo.FirstOrDefaultAsync(spec, cancellationToken);

        if (teacher is null)
        {
            return Result<bool>.NotFound($"المعلم برقم {request.TeacherId} غير موجود");
        }

        teacher.Status = TeacherStatus.Active;
        teacher.SuspensionReason = null;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
