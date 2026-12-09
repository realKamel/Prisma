using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Common.Constants;
using Prisma.Application.Features.Teachers.Queries.GetTeacherDashboard.GetTeacherDashboardData;
using Prisma.Domain.Aggregates.ChatAggregate;
using Prisma.Domain.Entities.EnrollmentAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.QuizAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Assignments;
using Prisma.Domain.Specifications.AuditLogs;
using Prisma.Domain.Specifications.Chat;
using Prisma.Domain.Specifications.Enrollments;
using Prisma.Domain.Specifications.Lessons;
using Prisma.Domain.Specifications.QuizAttemptSpecs;
using Prisma.Domain.Specifications.Quizzes;

namespace Prisma.Application.Features.Assistants.Queries.GetAssistantDashboard;

public class GetAssistantDashboardQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IIdentityService userManager
) : IRequestHandler<GetAssistantDashboardQuery, Result<GetAssistantDashboardResponse>>
{
    private const int ActivityCount = 10;
    private const decimal PassRatio = 0.5m;

    public async Task<Result<GetAssistantDashboardResponse>> Handle(
        GetAssistantDashboardQuery request,
        CancellationToken cancellationToken
    )
    {
        if (currentUser.UserId is not { } userId || currentUser.Email is not { } email)
            return Result<GetAssistantDashboardResponse>.Unauthorized();

        if (await userManager.FindByIdAsync(userId) is not Assistant assistant)
            return Result<GetAssistantDashboardResponse>.Unauthorized();

        if (assistant.TeacherId is not { } teacherId)
            return Result<GetAssistantDashboardResponse>.Forbidden();

        var teacher = await userManager.FindByIdAsync(teacherId);

        var claims = await userManager.GetClaimsAsync(assistant);
        var heldPolicies = claims
            .Where(c => c.Type == AppClaims.PermissionsClaim)
            .Select(c => c.Value)
            .ToHashSet();

        bool Can(string policy) => heldPolicies.Contains(policy);

        var now = DateTimeOffset.UtcNow;
        var weekStart = now.AddDays(-7);
        var prevWeekStart = now.AddDays(-14);

        var kpis = new List<KpiTile>();

        // ── Students (CanManageEnrollments) ────────────────────
        if (Can(AppClaims.Policies.CanManageEnrollments))
        {
            var enrollmentRepo = unitOfWork.GetOrCreateRepository<Enrollment, int>();

            var activeNow = await enrollmentRepo.CountAsync(
                new ActiveEnrollmentsSpec(teacherId),
                cancellationToken
            );
            var activeLastWeek = await enrollmentRepo.CountAsync(
                new ActiveEnrollmentsSpec(teacherId, before: weekStart),
                cancellationToken
            );
            var delta = activeNow - activeLastWeek;

            kpis.Add(new("students", activeNow, delta, Trend(delta)));
        }

        // ── Quizzes + ungraded work (CanEvaluateStudents) ──────
        if (Can(AppClaims.Policies.CanEvaluateStudents))
        {
            var quizAttemptRepo = unitOfWork.GetOrCreateRepository<QuizAttempt, int>();

            var quizzesThisWeek = await quizAttemptRepo.CountAsync(
                new QuizAttemptsSpec(teacherId, from: weekStart),
                cancellationToken
            );

            var gradedThisWeek = await quizAttemptRepo.ListAsync(
                new QuizAttemptWithProjectionSpec<QuizAttemptScoreInfo>(
                    teacherId,
                    weekStart,
                    now,
                    QuizAttemptStatus.Graded,
                    a => new QuizAttemptScoreInfo(a.Degree, a.Quiz!.TotalDegree)
                ),
                cancellationToken
            );

            var gradedLastWeek = await quizAttemptRepo.ListAsync(
                new QuizAttemptWithProjectionSpec<QuizAttemptScoreInfo>(
                    teacherId,
                    prevWeekStart,
                    weekStart,
                    QuizAttemptStatus.Graded,
                    a => new QuizAttemptScoreInfo(a.Degree, a.Quiz!.TotalDegree)
                ),
                cancellationToken
            );

            // Percentage points; stays 0 unless both weeks have graded attempts.
            var passRateDelta = 0d;
            if (PassRate(gradedThisWeek) is { } current && PassRate(gradedLastWeek) is { } previous)
                passRateDelta = Math.Round((current - previous) * 100);

            kpis.Add(new("quizzes", quizzesThisWeek, passRateDelta, Trend(passRateDelta)));
        }

        // ── Lessons (CanManageContent) ─────────────────────────
        if (Can(AppClaims.Policies.CanManageContent))
        {
            var lessonRepo = unitOfWork.GetOrCreateRepository<Lesson, int>();

            var totalLessons = await lessonRepo.CountAsync(
                new LessonsSpec(teacherId),
                cancellationToken
            );
            var newLessonsThisWeek = await lessonRepo.CountAsync(
                new LessonsSpec(teacherId, from: weekStart),
                cancellationToken
            );

            kpis.Add(new("lessons", totalLessons, newLessonsThisWeek, Trend(newLessonsThisWeek)));
        }
        // ── Tasks ──────────────────────────────────────────────
        var tasks = new List<DashboardTask>();

        if (Can(AppClaims.Policies.CanEvaluateStudents))
        {
            var assignmentsToGrade = await unitOfWork
                .GetOrCreateRepository<AssignmentSubmission, int>()
                .CountAsync(new AssignmentsToGradeSpecification(teacherId), cancellationToken);

            var quizzesToGrade = await unitOfWork
                .GetOrCreateRepository<QuizAttempt, int>()
                .CountAsync(new QuizzesToGradeSpecification(teacherId), cancellationToken);

            tasks.Add(new("assignments", assignmentsToGrade));
            tasks.Add(new("quizzes", quizzesToGrade));
        }

        var unreadMessages = await unitOfWork
            .GetOrCreateRepository<Conversation, Guid>()
            .CountAsync(new UnreadMessagesSpecification(userId), cancellationToken);

        tasks.Add(new("messages", unreadMessages));

        // ── Activities (the assistant's own actions) ───────────
        var auditRepo = unitOfWork.GetOrCreateRepository<AuditLog, long>();
        var activities = await auditRepo.ListAsync(
            new AuditLogWithProjectionSpec<ActivityItem>(
                email,
                take: ActivityCount,
                l => new ActivityItem(
                    l.Id,
                    l.Action,
                    l.TableName,
                    l.CreatedAt ?? DateTimeOffset.UtcNow
                )
            ),
            cancellationToken
        );

        var response = new GetAssistantDashboardResponse
        {
            Teacher = new DashboardTeacher(
                Name: $"{assistant.FirstName} {assistant.SecondName}",
                SupervisorName: teacher is null
                    ? string.Empty
                    : $"{teacher.FirstName} {teacher.SecondName}"
            ),
            Kpis = kpis,
            Activities = activities.ToList(),
        };

        return Result<GetAssistantDashboardResponse>.Success(response);
    }

    private static string Trend(double delta) =>
        delta > 0 ? "up"
        : delta < 0 ? "down"
        : "flat";

    private static double? PassRate(IList<QuizAttemptScoreInfo> attempts) =>
        attempts.Count == 0
            ? null
            : attempts.Count(a => a.Degree >= a.TotalDegree * PassRatio) / (double)attempts.Count;

    public sealed record QuizAttemptScoreInfo(decimal Degree, decimal TotalDegree);
}
