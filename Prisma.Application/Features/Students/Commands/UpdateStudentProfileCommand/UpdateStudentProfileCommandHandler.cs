using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Students.Commands.UpdateStudentProfileCommand;

public sealed class UpdateStudentProfileCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : ICommandHandler<UpdateStudentProfileCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(
        UpdateStudentProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;
        if (userId == null)
            return Result.Unauthorized("User is not authenticated.");

        var studentRepository = unitOfWork.GetOrCreateRepository<Student, Guid>();
        var student = await studentRepository.GetByIdAsync(userId.Value, cancellationToken);

        if (student == null)
            return Result.NotFound($"Student with id '{userId.Value}' was not found");

        student.FirstName = request.FirstName.Trim();
        student.SecondName = request.secondName.Trim();
        student.ThirdName = request.thirdName.Trim();
        student.LastName = request.LastName.Trim();
        student.PhoneNumber = request.Mobile.Trim();
        student.AcademicYearId = request.Grade;
        student.ParentPhoneNumber = request.ParentMobile.Trim();

        studentRepository.Update(student);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Success");
    }
}
