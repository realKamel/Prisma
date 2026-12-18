using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Teachers.Commands.SuspendTeacher;

public sealed record SuspendTeacherCommand(Guid TeacherId, string Reason) : ICommand<Result<bool>>;

public record SuspendTeacherRequest(string Reason);
