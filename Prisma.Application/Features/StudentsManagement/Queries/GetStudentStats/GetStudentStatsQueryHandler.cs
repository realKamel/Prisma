using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.StudentsManagement.Dtos;
using Prisma.Domain.Entities.EnrollmentAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.QuizAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentStats;

internal sealed class GetStudentStatsQueryHandler(IUnitOfWork unitOfWork)
    : IQueryHandler<GetStudentStatsQuery, StudentStatsDto>
{
    public async Task<StudentStatsDto> Handle(
        GetStudentStatsQuery request,
        CancellationToken cancellationToken
    )
    {
        var enrollmentRepo = unitOfWork.GetOrCreateRepository<Enrollment, int>();
        var quizAttemptRepo = unitOfWork.GetOrCreateRepository<QuizAttempt, int>();
        var sectionProgressRepo = unitOfWork.GetOrCreateRepository<SectionProgress, int>();
        var assignmentSubmissionRepo = unitOfWork.GetOrCreateRepository<
            AssignmentSubmission,
            int
        >();

        var enrollments = await enrollmentRepo.ListAsync(
            new StatsEnrollmentsByStudentSpec(request.StudentId),
            cancellationToken
        );
        var quizAttempts = await quizAttemptRepo.ListAsync(
            new StatsQuizAttemptsByStudentSpec(request.StudentId),
            cancellationToken
        );
        var sectionProgresses = await sectionProgressRepo.ListAsync(
            new StatsSectionProgressByStudentSpec(request.StudentId),
            cancellationToken
        );
        var submissions = await assignmentSubmissionRepo.ListAsync(
            new StatsAssignmentSubmissionsByStudentSpec(request.StudentId),
            cancellationToken
        );

        var lessons = enrollments.Count;
        var avgQuiz =
            quizAttempts.Count != 0
                ? quizAttempts.Average(q => (q.Degree / q.Quiz.TotalDegree) * 100)
                : 0;

        // Sum of completion percentages as proxy for "hours" (0-100 scale per section)
        var hours = sectionProgresses.Sum(sp => sp.Percentage) / 100;

        // Submissions that don't have a FileUrl yet = pending
        var pending = submissions.Count(s => string.IsNullOrEmpty(s.FileUrl));

        return new StudentStatsDto(lessons, avgQuiz, hours, pending);
    }
}
