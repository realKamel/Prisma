using Prisma.Domain.Common;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;

namespace Prisma.Domain.Entities.QuizAggregate;

public class Quiz : BaseEntity
{
    public string? Title { get; set; }
    public string? Description { get; set; }

    public TimeSpan TimeInMinutes { get; set; }

    // public TimeDuration TimeDuration { get; set; }

    public decimal TotalDegree { get; set; }
    public QuizScope Scope { get; set; }

    public int? LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    public Guid? TeacherId { get; set; }

    public Teacher? Teacher { get; set; }
    public int? AcademicYearId { get; set; }
    public AcademicYear? AcademicYear { get; set; }

    // if null => avail
    public DateTimeOffset? AvailableFrom { get; set; }

    public DateTimeOffset? DueDate { get; set; }

    public ICollection<QuizQuestion> Questions { get; set; } = [];
    public ICollection<QuizAttempt> Attempts { get; set; } = [];

    // public void AddQuestion(Question question, decimal questionMaxScore)
    // {
    //     ArgumentNullException.ThrowIfNull(question);
    //
    //     Questions.Add(
    //         new QuizQuestion()
    //         {
    //             QuizId = this.Id,
    //             Question = question,
    //             QuestionId = question.Id,
    //             Degree = questionMaxScore,
    //         }
    //     );
    // }
}
