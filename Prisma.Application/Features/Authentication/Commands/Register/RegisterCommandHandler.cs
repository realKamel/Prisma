using Ardalis.Result;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Prisma.Application.Abstractions.Email;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Quizzes;
using Prisma.Domain.Specifications.Registration;
using Prisma.Domain.ValueObjects.UserDomain;

namespace Prisma.Application.Features.Authentication.Commands.Register;

internal sealed class RegisterCommandHandler(
    IIdentityService identityService,
    IPasswordHasher<User> passwordHasher,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    ILogger<RegisterCommandHandler> logger
) : ICommandHandler<RegisterCommand, Result<RegisterResponse>>
{
    public async Task<Result<RegisterResponse>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken
    )
    {
        var now = DateTimeOffset.UtcNow;
        var errors = new List<ValidationError>();

        // 1. Contact details through the domain value objects. The errors are re-keyed to the request's
        //    field names, so the wizard knows which step to send the student back to.
        var email = EmailAddress.Create(request.Email);
        var phone = PhoneNumber.Create(request.PhoneNumber);
        var parentPhone = PhoneNumber.Create(request.ParentPhoneNumber);

        if (!email.IsSuccess)
            errors.AddRange(Rekey(email.ValidationErrors, "Email"));
        if (!phone.IsSuccess)
            errors.AddRange(Rekey(phone.ValidationErrors, "PhoneNumber"));
        if (!parentPhone.IsSuccess)
            errors.AddRange(Rekey(parentPhone.ValidationErrors, "ParentPhoneNumber"));

        if (phone.IsSuccess && parentPhone.IsSuccess && phone.Value.Value == parentPhone.Value.Value)
        {
            errors.Add(
                new ValidationError("ParentPhoneNumber", "The parent's number must be different from yours.")
            );
        }

        // 2. The grade must exist.
        var validYearIds = await unitOfWork
            .GetOrCreateRepository<AcademicYear, int>()
            .ListAsync(new AllAcademicYearsSpecification<int>(a => a.Id), cancellationToken);

        if (!validYearIds.Contains(request.AcademicYear!.Value))
            errors.Add(new ValidationError("AcademicYear", "Choose a valid grade."));

        if (errors.Count > 0)
            return Result<RegisterResponse>.Invalid(errors);

        // 3. The names, and the normalised student we will keep until the code is confirmed.
        var created = Student.Create(
            request.FirstName,
            request.SecondName,
            email.Value.Value,
            phone.Value.Value,
            request.AcademicYear,
            parentPhone.Value.Value,
            request.ThirdName,
            request.LastName
        );

        if (!created.IsSuccess)
            return Result<RegisterResponse>.Invalid(created.ValidationErrors.ToList());

        var student = created.Value;

        // 4. Real accounts only. Pending sign-ups never block anyone.
        if (await identityService.FindByEmailAsync(student.Email!) is not null)
            errors.Add(new ValidationError("Email", "An account with this email already exists."));

        if (await identityService.FindByPhoneNumberAsync(student.PhoneNumber!, cancellationToken) is not null)
            errors.Add(new ValidationError("PhoneNumber", "An account with this number already exists."));

        if (errors.Count > 0)
            return Result<RegisterResponse>.Invalid(errors);

        // 5. Create the pending sign-up, or update the one for this email (the student went back and
        //    changed something, or pressed register twice).
        var passwordHash = passwordHasher.HashPassword(student, request.Password);
        var repository = unitOfWork.GetOrCreateRepository<PendingRegistration, Guid>();

        var pending = await repository.FirstOrDefaultAsync(
            new PendingRegistrationByEmailSpec(student.Email!),
            cancellationToken
        );

        if (pending is null)
        {
            pending = PendingRegistration.Create(student, passwordHash, now);
            repository.Add(pending);
        }
        else
        {
            pending.Update(student, passwordHash, now);
        }

        // 6. Send a code, unless one was sent very recently. The code already in their inbox stays valid.
        var allowedAt = pending.NextSendAllowedAt(now);
        if (allowedAt is null)
        {
            var code = pending.IssueCode(now);

            // Sent before saving: if delivery fails nothing is stored and the student can just try again.
            await emailService.SendAsync(
                student.Email!,
                RegistrationEmail.Subject,
                RegistrationEmail.Body(code, PendingRegistration.CodeLifetime)
            );
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await SweepExpiredAsync(repository, now, cancellationToken);

        // If nothing was sent, the wizard counts down to when sending is allowed again.
        return Result.Success(new RegisterResponse(allowedAt ?? pending.ResendAvailableAt));
    }

    /// <summary>
    /// Deletes a few abandoned sign-ups. It piggybacks on registrations instead of running as a
    /// background job, and it must never make a registration fail.
    /// </summary>
    private async Task SweepExpiredAsync(
        IRepository<PendingRegistration, Guid> repository,
        DateTimeOffset now,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var expired = await repository.ListAsync(
                new ExpiredPendingRegistrationsSpec(now - PendingRegistration.ExpireAfter),
                cancellationToken
            );

            if (expired.Count == 0)
                return;

            foreach (var row in expired)
                row.Wipe();

            repository.DeleteRange(expired);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Most likely another request swept the same rows first.
            logger.LogWarning(ex, "Sweeping expired pending registrations failed.");
        }
    }

    private static IEnumerable<ValidationError> Rekey(IEnumerable<ValidationError> errors, string field) =>
        errors.Select(e => new ValidationError(field, e.ErrorMessage));
}