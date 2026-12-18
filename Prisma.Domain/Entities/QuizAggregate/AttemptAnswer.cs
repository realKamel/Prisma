using Prisma.Domain.Common;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Domain.Entities.QuizAggregate;

public sealed class AttemptAnswer : BaseEntity
{
    public int QuizAttemptId { get; set; }
    public QuizAttempt QuizAttempt { get; set; }

    public Guid StudentId { get; set; }
    public Student Student { get; set; }

    public int QuestionId { get; set; }
    public Question Question { get; set; }

    public int? ChoiceId { get; set; }
    public Choice? Choice { get; set; }

    public decimal? Score { get; set; }
    public bool? IsCorrect { get; set; }
    public string? TextAnswer { get; set; }

    // Client-generated, monotonic (time-based) sequence used to ignore stale writes.
    public long ClientSeq { get; set; }
    public uint Version { get; set; }
}
