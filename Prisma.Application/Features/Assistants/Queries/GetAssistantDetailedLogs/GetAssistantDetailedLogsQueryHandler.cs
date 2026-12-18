using System.Linq.Expressions;
using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.AuditLogs;

namespace Prisma.Application.Features.Assistants.Queries.GetAssistantDetailedLogs;

internal sealed class GetAssistantDetailedLogsQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : IQueryHandler<GetAssistantDetailedLogsQuery, Result<PagedList<DetailedLogItemDto>>>
{
    // AuditLog.TableName -> (permission area, entity shown).
    // Child tables fold into their parent. Tables not listed here are never returned.
    private static readonly Dictionary<string, (string Area, string Entity)> Tables = new()
    {
        // CanManageEnrollments
        ["Student"] = ("enrollments", "Student"),
        ["RedeemCode"] = ("enrollments", "RedeemCode"),
        ["GeneratedCode"] = ("enrollments", "RedeemCode"),
        // CanManageContent
        ["Lesson"] = ("content", "Lesson"),
        ["Section"] = ("content", "Lesson"),
        ["Assignment"] = ("content", "Assignment"),
        // CanEvaluateStudents
        ["Quiz"] = ("evaluation", "Quiz"),
        ["QuizAttempt"] = ("evaluation", "QuizAttempt"),
        ["AssignmentSubmission"] = ("evaluation", "AssignmentSubmission"),
        // CanViewReports
        ["Report"] = ("reports", "Report"),
    };

    private static readonly Expression<Func<AuditLog, AssistantLogInfo>> Selector = l =>
        new AssistantLogInfo(l.Id, l.Action, l.TableName, l.EntityId, l.CreatedAt);

    public async Task<Result<PagedList<DetailedLogItemDto>>> Handle(
        GetAssistantDetailedLogsQuery request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Result.Unauthorized();
        }

        var userEmail = currentUserService.Email ?? string.Empty;

        // PaginationParams caps PageSize at 50 but doesn't stop 0 or negatives.
        var pageNumber = Math.Max(1, request.Pagination.PageNumber);
        var pageSize = Math.Max(1, request.Pagination.PageSize);

        var area = request.Type?.Trim().ToLowerInvariant();
        var tables = Tables
            .Where(t => area is null || t.Value.Area == area)
            .Select(t => t.Key)
            .ToArray();

        // Unknown area: no filter, same as "all".
        if (tables.Length == 0)
        {
            tables = [.. Tables.Keys];
        }

        Expression<Func<AuditLog, bool>> filter = l =>
            l.UserEmail == userEmail && l.TableName != null && tables.Contains(l.TableName);

        var auditLogRepository = unitOfWork.GetOrCreateRepository<AuditLog, long>();

        var totalCount = await auditLogRepository.CountAsync(
            new PagedLogsOrderByCreatedAtSpec<AssistantLogInfo>(filter, Selector),
            cancellationToken
        );

        var logs = await auditLogRepository.ListAsync(
            new PagedLogsOrderByCreatedAtSpec<AssistantLogInfo>(
                filter,
                Selector,
                skip: (pageNumber - 1) * pageSize,
                take: pageSize
            ),
            cancellationToken
        );

        var studentRepository = unitOfWork.GetOrCreateRepository<Student, Guid>();

        var items = new List<DetailedLogItemDto>();

        foreach (var log in logs)
        {
            var (logArea, entity) = Tables[log.TableName!];
            string? studentName = null;
            string? grade = null;

            if (entity == "Student" && Guid.TryParse(log.EntityId, out var studentGuid))
            {
                var student = await studentRepository.FirstOrDefaultAsync(
                    new StudentWithAcademicYearSpec(studentGuid),
                    cancellationToken
                );

                if (student is not null)
                {
                    studentName = FullName(student);
                    grade = student.AcademicYear?.Title;
                }
            }

            items.Add(
                new DetailedLogItemDto(
                    Id: log.Id,
                    Area: logArea,
                    Entity: entity,
                    Action: log.Action,
                    Student: studentName,
                    Grade: grade,
                    Time: log.CreatedAt ?? DateTimeOffset.UtcNow
                )
            );
        }

        return new PagedList<DetailedLogItemDto>(items, totalCount, pageNumber, pageSize);
    }

    private static string? FullName(Student student)
    {
        var name = $"{student.FirstName} {student.LastName}".Trim();
        return name.Length > 0 ? name : student.UserName;
    }
}

public record AssistantLogInfo(
    long Id,
    string? Action,
    string? TableName,
    string? EntityId,
    DateTimeOffset? CreatedAt
);