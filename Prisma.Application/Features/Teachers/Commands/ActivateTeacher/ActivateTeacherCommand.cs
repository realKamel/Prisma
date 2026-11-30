using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Teachers.Commands.ActivateTeacher;

public record ActivateTeacherCommand(Guid TeacherId) : ICommand<Result<bool>>;
