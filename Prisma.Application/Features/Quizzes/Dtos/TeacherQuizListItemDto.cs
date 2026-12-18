namespace Prisma.Application.Features.Quizzes.Dtos;

public sealed class TeacherQuizListItemDto
{
    public int QuizId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public double DurationMinutes { get; init; }
    public int QuestionsCount { get; init; }
    public decimal TotalDegree { get; init; }
    public DateTimeOffset? AvailableFrom { get; init; }
    public DateTimeOffset? DueDate { get; init; }

    // Attempts summary
    public int SubmittedCount { get; init; } // Submitted + Graded (total who attempted)
    public int PendingGradingCount { get; init; } // Status == Submitted (needs manual grading)
    public double? AverageScore { get; init; } // null if no Graded attempts yet

    // Computed status
    public string Status { get; init; } = string.Empty; // "active" | "pending_grading" | "completed"
}

public sealed record TeacherQuizzesListResponseDto
{
    public IList<TeacherQuizListItemDto> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}
