using Ardalis.Result;
using MediatR;

namespace Prisma.Application.Features.Assignments.Commands.DeleteAssignmentSubmission;

public sealed record DeleteAssignmentSubmissionCommand(Guid LessonId) : IRequest<Result>;
