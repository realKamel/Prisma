using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Domain.Entities.QuizAggregate;

public sealed class ComprehensiveExam : Quiz
{
    public TimeDuration TimeDuration { get; set; }
    public Guid? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }

    public int? AcademicYearId { get; set; }
    public AcademicYear? AcademicYear { get; set; }

    // if null => avail
    public DateTimeOffset? AvailableFrom { get; set; }

    public DateTimeOffset? DueDate { get; set; }
}
