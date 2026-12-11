using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Domain.Entities.QuizAggregate;

public sealed class LessonQuiz : Quiz
{
    public TimeDuration TimeDuration { get; set; }
    public int? LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    public ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
    public ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
}
