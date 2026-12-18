namespace Prisma.Domain.Aggregates.NotificationAggregate;

public enum NotificationType
{
    None = 0,

    // Shared (0 - 100)
    MessageReceived = 1,

    // Manual
    Announcement = 2,

    // Staff (200-299)
    EnrollmentCreated = 200,
    EnrollmentCompleted = 201,
    StudentAssignmentSubmitted = 202,

    VideoProcessingCompleted = 203,
    VideoProcessingFailed = 204,

    FileProcessingFailed = 205,
    FileProcessingMarkedFileAvailable = 206,

    LessonAutoPublishingCompleted = 207,
    LessonAutoPublishingFailed = 208,

    // Student(300-399)
    LessonPublished = 300,
    LessonUpdated = 301,

    ExamPublished = 302,
    ExamScorePublished = 303,

    AssignmentGraded = 304,
}
