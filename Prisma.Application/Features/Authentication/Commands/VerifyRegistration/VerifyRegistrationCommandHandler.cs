using Ardalis.Result;
using Microsoft.AspNetCore.Identity;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.Constants;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Registration;
using Prisma.Domain.ValueObjects.UserDomain;

namespace Prisma.Application.Features.Authentication.Commands.VerifyRegistration;

internal sealed class VerifyRegistrationCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityService identityService,
    UserManager<User> userManager
) : ICommandHandler<VerifyRegistrationCommand, Result>
{
    // One message for every failure (unknown email, expired, wrong, out of attempts):
    // the response never says which one it was.
    private static readonly ValidationError WrongCode = new("Code", "The code is wrong or has expired.");

    public async Task<Result> Handle(
        VerifyRegistrationCommand request,
        CancellationToken cancellationToken
    )
    {
        var now = DateTimeOffset.UtcNow;

        var email = EmailAddress.Create(request.Email);
        if (!email.IsSuccess)
            return Result.Invalid(WrongCode);

        var repository = unitOfWork.GetOrCreateRepository<PendingRegistration, Guid>();
        var pending = await repository.FirstOrDefaultAsync(
            new PendingRegistrationByEmailSpec(email.Value.Value),
            cancellationToken
        );

        if (pending is null || !pending.TryConsumeAttempt(now))
            return Result.Invalid(WrongCode);

        // The attempt is saved BEFORE the code is compared, so a guess is always counted.
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!pending.CodeMatches(request.Code))
            return Result.Invalid(WrongCode);

        // The code is right. Someone may have taken the email or phone since register.
        if (await identityService.FindByEmailAsync(pending.Email) is not null)
            return Result.Invalid(new ValidationError("Email", "An account with this email already exists."));

        if (await identityService.FindByPhoneNumberAsync(pending.PhoneNumber, cancellationToken) is not null)
            return Result.Invalid(new ValidationError("PhoneNumber", "An account with this number already exists."));

        var created = Student.Create(
            pending.FirstName,
            pending.SecondName,
            pending.Email,
            pending.PhoneNumber,
            pending.AcademicYearId,
            pending.ParentPhoneNumber,
            pending.ThirdName,
            pending.LastName
        );

        if (!created.IsSuccess)
            return Result.Error("Something went wrong.");

        var student = created.Value;
        student.PasswordHash = pending.PasswordHash;
        student.EmailConfirmed = true;

        // No password argument: the hash is already on the student.
        var createResult = await userManager.CreateAsync(student);
        if (!createResult.Succeeded)
        {
            return Result.Invalid(
                createResult
                    .Errors.Select(e =>
                        new ValidationError(
                            e.Code is "DuplicateEmail" or "DuplicateUserName" or "InvalidEmail" ? "Email" : e.Code,
                            e.Description
                        )
                    )
                    .ToList()
            );
        }

        var roleResult = await userManager.AddToRoleAsync(student, AppRoles.Student);
        if (!roleResult.Succeeded)
        {
            // Don't leave a student without a role behind.
            await userManager.DeleteAsync(student);
            return Result.Error("Something went wrong.");
        }

        pending.Wipe();
        repository.Delete(pending);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.NoContent();
    }
}