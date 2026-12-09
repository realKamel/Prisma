using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Prisma.Domain.Common;

namespace Prisma.Domain.Entities.UserAggregate;

/// <summary>
/// A sign-up waiting for its email code. No user exists until the code is confirmed, so an unfinished
/// sign-up can never block someone else's email or phone. All the code rules live here.
/// </summary>
public sealed class PendingRegistration : BaseEntity<Guid>
{
    public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);
    public static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);

    /// <summary>Rows not touched for this long are swept away by the register handler.</summary>
    public static readonly TimeSpan ExpireAfter = TimeSpan.FromHours(24);

    private const int MaxAttempts = 5;
    private const int MaxSendsPerHour = 5;
    private static readonly TimeSpan SendWindow = TimeSpan.FromHours(1);

    // Already validated and normalised: lower-case email, E.164 phones.
    public string Email { get; private set; } = default!;
    public string PhoneNumber { get; private set; } = default!;
    public string ParentPhoneNumber { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string SecondName { get; private set; } = default!;
    public string? ThirdName { get; private set; }
    public string? LastName { get; private set; }
    public int? AcademicYearId { get; private set; }

    /// <summary>Output of IPasswordHasher. The plain password is never stored.</summary>
    public string PasswordHash { get; private set; } = default!;

    public byte[] CodeHash { get; private set; } = [];
    public DateTimeOffset CodeExpiresAt { get; private set; }
    public int Attempts { get; private set; }
    public int SendCount { get; private set; }
    public DateTimeOffset SendWindowStartedAt { get; private set; }
    public DateTimeOffset LastSentAt { get; private set; }

    /// <summary>When the wizard may offer "send again".</summary>
    public DateTimeOffset ResendAvailableAt => LastSentAt + ResendCooldown;

    private PendingRegistration() { } // EF Core

    public static PendingRegistration Create(Student student, string passwordHash, DateTimeOffset now)
    {
        var pending = new PendingRegistration
        {
            Id = Guid.CreateVersion7(),
            CreatedAt = now,
            SendWindowStartedAt = now,
            // Pretend the last send was a cooldown ago, so a brand-new row may send straight away.
            LastSentAt = now - ResendCooldown,
        };
        pending.Update(student, passwordHash, now);
        return pending;
    }

    /// <summary>
    /// Replaces the sign-up details. It never touches the code state on purpose: resetting the attempt
    /// counter here would let someone re-submit the form to get unlimited guesses.
    /// </summary>
    public void Update(Student student, string passwordHash, DateTimeOffset now)
    {
        Email = student.Email!;
        PhoneNumber = student.PhoneNumber!;
        ParentPhoneNumber = student.ParentPhoneNumber;
        FirstName = student.FirstName;
        SecondName = student.SecondName;
        ThirdName = student.ThirdName;
        LastName = student.LastName;
        AcademicYearId = student.AcademicYearId;
        PasswordHash = passwordHash;
        UpdatedAt = now;
    }

    /// <summary>Null when a code may be sent now; otherwise when sending is allowed again (cooldown, then the hourly cap).</summary>
    public DateTimeOffset? NextSendAllowedAt(DateTimeOffset now)
    {
        var afterCooldown = LastSentAt + ResendCooldown;
        if (now < afterCooldown)
            return afterCooldown;

        var windowEnd = SendWindowStartedAt + SendWindow;
        if (now < windowEnd && SendCount >= MaxSendsPerHour)
            return windowEnd;

        return null;
    }

    /// <summary>Makes a new 6-digit code, keeps only its hash, and returns the code to put in the email.</summary>
    public string IssueCode(DateTimeOffset now)
    {
        if (now >= SendWindowStartedAt + SendWindow)
        {
            SendWindowStartedAt = now;
            SendCount = 0;
        }

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);

        CodeHash = Hash(code);
        CodeExpiresAt = now + CodeLifetime;
        Attempts = 0;
        SendCount++;
        LastSentAt = now;
        UpdatedAt = now;
        return code;
    }

    /// <summary>
    /// Uses up one attempt; false when there is no live code or no attempts are left.
    /// Save BEFORE calling <see cref="CodeMatches"/>, so a guess is always counted first.
    /// </summary>
    public bool TryConsumeAttempt(DateTimeOffset now)
    {
        if (CodeHash.Length == 0 || now >= CodeExpiresAt || Attempts >= MaxAttempts)
            return false;

        Attempts++;
        return true;
    }

    public bool CodeMatches(string code) =>
        code.Length == 6
        && code.All(char.IsAsciiDigit)
        && CryptographicOperations.FixedTimeEquals(Hash(code), CodeHash);

    /// <summary>
    /// Blanks everything secret or personal. Call before deleting: BaseEntity may turn a delete into
    /// a soft delete, and the row must not keep a password hash or phone numbers.
    /// </summary>
    public void Wipe()
    {
        Email = string.Empty;
        PhoneNumber = string.Empty;
        ParentPhoneNumber = string.Empty;
        FirstName = string.Empty;
        SecondName = string.Empty;
        ThirdName = null;
        LastName = null;
        PasswordHash = string.Empty;
        CodeHash = [];
    }

    // Tied to this row's id, so a hash can't be reused on another registration.
    private byte[] Hash(string code) => SHA256.HashData(Encoding.UTF8.GetBytes($"{Id:N}:{code}"));
}