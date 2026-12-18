using Prisma.Domain.Common;

namespace Prisma.Domain.Entities.QuizAggregate;

public sealed class Choice : BaseEntity
{
    public int QuestionId { get; set; }
    public MCQQuestion Question { get; set; }

    public string? Text { get; set; }
    public bool IsCorrect { get; set; }
}
