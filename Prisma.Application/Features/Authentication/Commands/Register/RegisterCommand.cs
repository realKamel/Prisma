using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Authentication.Commands.Register;

public record RegisterCommand(
    string FirstName,
    string SecondName,
    string ThirdName,
    string LastName,
    string PhoneNumber,
    string Email,
    string Password,
    string ConfirmPassword,
    int? AcademicYear,
    string ParentPhoneNumber
) : ICommand<Result<RegisterResponse>>;

/// <summary>The wizard starts its "send again" countdown from this.</summary>
public sealed record RegisterResponse(DateTimeOffset ResendAvailableAt);

/// <summary>The one place the code email is written, shared by register and resend.</summary>
internal static class RegistrationEmail
{
    public const string Subject = "كود تأكيد حسابك";

    public static string Body(string code, TimeSpan lifetime) =>
        $"كود تأكيد حسابك: {code}\n"
        + $"الكود صالح لمدة {(int)lifetime.TotalMinutes} دقايق.\n"
        + "لو إنت ماطلبتش إنشاء حساب، تجاهل الرسالة دي.";
}