using Prisma.Application.Common.DTOs;

namespace Prisma.API.Features.Lessons.RequestsAndResponses;

public sealed record AttachLessonAssignmentRequest(
    decimal TotalMarks,
    DateTimeOffset? AssignmentDueDate,
    FileMetadataDto File
);
