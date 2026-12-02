using Ardalis.Result;
using Prisma.Domain.Aggregates.FileObjectAggregate;
using Prisma.Domain.Aggregates.FileObjectAggregate.Events;
using Prisma.Domain.Common;
using Prisma.Domain.DomainEvents.LessonEvents;
using Prisma.Domain.Entities.EnrollmentAggregate;
using Prisma.Domain.Entities.PaymentAggregate;
using Prisma.Domain.Entities.QuizAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.ValueObjects.ContentDomain;
using Prisma.Domain.ValueObjects.EnrollmentDomain;

namespace Prisma.Domain.Entities.LessonAggregate;

public sealed class Lesson : BaseEntity
{
    public Guid PublicId { get; init; } = Guid.CreateVersion7();
    public string? Title { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public Money Money { get; set; } = Money.Zero();
    public TimeDuration TimeDuration { get; set; } = TimeDuration.Zero;
    public string? ImageThumbnailUrl { get; set; }

    public FileObject? ImageFileObject { get; set; }
    public Guid? ImageFileObjectId { get; set; }

    public string? VideoUrl { get; set; }
    public bool AutoPublish { get; private set; }
    public LessonStatus Status { get; set; }

    // public DateTimeOffset? EndDate { get; set; }

    //represent a global lesson Validity Range for all (optional)
    public DateRange? ValidityRange { get; set; }

    //represents per enrollment lesson Validity Range for one student (must as of business)
    public TimeDuration ValidityDuration { get; set; } = TimeDuration.Zero;

    public bool IsEligible { get; set; }

    public string? Transcript { get; set; }
    public string? Summary { get; set; }

    public ICollection<LessonTranscriptChunk> Chunks { get; set; } = [];

    public Guid? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }

    public ICollection<AcademicYearLesson> AcademicYears { get; set; } = [];

    public ICollection<Section> Sections { get; set; } = [];

    // public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    public int? AssignmentId { get; set; }
    public Assignment? Assignment { get; set; }

    // public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    public int? QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = [];
    public ICollection<RedeemCode> RedeemCodes { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
    public ICollection<LessonMaterial> LessonMaterials { get; set; } = [];

    public ICollection<string> Outcomes { get; set; } = [];

    //self-relation
    public int? PrerequisiteId { get; set; }
    public Lesson? Prerequisite { get; set; }

    public bool AreAllPartsReady =>
        Sections.All(x => x.IsReady)
        && (AssignmentId is null || Assignment.IsReady)
        && LessonMaterials.All(x => x.IsReady);

    //TODO:complete the impl

    private Lesson() { }

    /// <summary>
    /// Factory method to create a lesson in valid state
    /// </summary>
    /// <param name="title">Lesson Title</param>
    /// <param name="description"></param>
    /// <param name="prerequisiteId"></param>
    /// <param name="isPublished"></param>
    /// <param name="outcomes"></param>
    /// <param name="teacherId"></param>
    /// <param name="price">Amount of Money</param>
    /// <param name="currency">The Currency Used</param>
    /// <param name="durationInSeconds">Lesson Total Duration in Seconds</param>
    /// <returns></returns>
    public static Result<Lesson> Create(
        string title,
        string? description,
        int? prerequisiteId,
        bool isPublished,
        IReadOnlyList<string> outcomes,
        Guid teacherId,
        decimal price,
        string currency,
        long durationInSeconds
    )
    {
        var moneyResult = Money.Create(price, currency);

        if (!moneyResult.IsSuccess)
        {
            return Result.Invalid(moneyResult.ValidationErrors);
        }

        var timeDurationResult = TimeDuration.Create(durationInSeconds);

        if (!timeDurationResult.IsSuccess)
        {
            return Result.Invalid(timeDurationResult.ValidationErrors);
        }

        var lessonStatus = isPublished ? LessonStatus.Active : LessonStatus.Drafted;

        var lesson = new Lesson
        {
            Title = title,
            Description = description,
            Money = moneyResult.Value,
            PrerequisiteId = prerequisiteId,
            TimeDuration = timeDurationResult,
            Status = lessonStatus,
            Outcomes = [.. outcomes],
            TeacherId = teacherId,
        };

        return Result.Success(lesson);
    }

    /// <summary>
    /// Factory method to create a lesson in valid state
    /// </summary>
    /// <param name="title">Lesson Title</param>
    /// <param name="description"></param>
    /// <param name="prerequisiteId"></param>
    /// <param name="isPublished"></param>
    /// <param name="outcomes"></param>
    /// <param name="teacherId"></param>
    /// <param name="price">Amount of Money</param>
    /// <param name="currency">The Currency Used</param>
    /// <param name="durationInSeconds">Lesson Total Duration in Seconds</param>
    /// <param name="validTill">DateTime with offset to represent how long will the lesson be valid for student </param>
    /// <returns></returns>
    public static Result<Lesson> Create(
        string title,
        string? description,
        int prerequisiteId,
        bool isPublished,
        IReadOnlyList<string> outcomes,
        Guid teacherId,
        decimal price,
        string currency,
        int durationInSeconds,
        DateTimeOffset validTill
    )
    {
        var moneyResult = Money.Create(price, currency);

        if (!moneyResult.IsSuccess)
        {
            return Result.Invalid(moneyResult.ValidationErrors);
        }

        var validityResult = DateRange.Create(DateTimeOffset.Now, validTill);

        if (!validityResult.IsSuccess)
        {
            return Result.Invalid(validityResult.ValidationErrors);
        }

        var timeDurationResult = TimeDuration.Create(durationInSeconds);

        if (!timeDurationResult.IsSuccess)
        {
            return Result.Invalid(timeDurationResult.ValidationErrors);
        }

        var lessonStatus = isPublished ? LessonStatus.Active : LessonStatus.Drafted;

        var lesson = new Lesson
        {
            Title = title,
            Description = description,
            Money = moneyResult.Value,
            PrerequisiteId = prerequisiteId,
            TimeDuration = timeDurationResult,
            Status = lessonStatus,
            Outcomes = [.. outcomes],
            TeacherId = teacherId,
            ValidityRange = validityResult,
        };

        return Result.Success(lesson);
    }

    public void AddAssignment(Assignment assignment)
    {
        Assignment = assignment;
    }

    public void WithAutoPublish(bool autoPublish = true)
    {
        AutoPublish = autoPublish;
    }

    public void AttachToAcademicYear(AcademicYear academicYear)
    {
        ArgumentNullException.ThrowIfNull(academicYear);
        AcademicYears.Add(new AcademicYearLesson { AcademicYearId = academicYear.Id });
    }

    public void AddSection(Section section)
    {
        Sections.Add(section);
    }

    public Result<Assignment> AddAssignment(
        Guid fileObjectId,
        decimal totalMarks,
        DateTimeOffset? dueDate,
        string? title = null
    )
    {
        if (Assignment is not null)
        {
            return Result.Invalid(
                new ValidationError(nameof(Assignment), "This lesson already has an assignment.")
            );
        }

        var result = Assignment.Create(fileObjectId, totalMarks, dueDate, title);

        if (!result.IsSuccess)
        {
            return result.Map();
        }

        result.Value.AttachTo(this);

        Assignment = result.Value;

        return Result.Success(result.Value);
    }

    public void RemoveAssignment()
    {
        if (AssignmentId is null)
            return;

        AddDomainEvent(new FileObjectDeattached(Assignment.FileObjectId));

        Assignment = null;
        AssignmentId = null;
    }

    public Result<LessonMaterial> AddMaterial(Guid fileObjectId)
    {
        var result = LessonMaterial.Create(fileObjectId);

        if (!result.IsSuccess)
        {
            return result.Map();
        }

        result.Value.AttachTo(this);

        LessonMaterials.Add(result.Value);

        return Result.Success(result);
    }

    public Result RemoveMaterial(int materialId)
    {
        var materialToDelete = LessonMaterials.FirstOrDefault(m => m.Id == materialId);

        if (materialToDelete is null)
            return Result.Success();

        AddDomainEvent(new FileObjectDeattached(materialToDelete.FileObjectId));

        LessonMaterials.Remove(materialToDelete);

        return Result.Success();
    }

    public void SetCover(Guid fileObjectId)
    {
        ImageFileObjectId = fileObjectId;
    }

    public Result Publish()
    {
        if (!AreAllPartsReady)
        {
            return Result.Invalid(
                new ValidationError("Lesson", "All lesson files must be ready before publishing.")
            );
        }

        if (Status == LessonStatus.Active)
        {
            return Result.Success();
        }

        Status = LessonStatus.Active;

        AddDomainEvent(new LessonPublishedDomainEvent(Id));

        return Result.Success();
    }

    public void MarkPublishFailed()
    {
        Status = LessonStatus.UnPublish;

        AddDomainEvent(new LessonPublishingFailedDomainEvent(Id));
    }

    public Result TryAutoPublish()
    {
        if (!AutoPublish || !AreAllPartsReady)
        {
            return Result.Success();
        }

        return Publish();
    }
}
