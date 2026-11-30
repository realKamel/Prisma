using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Students.Commands.UpdateStudentProfileCommand;

public record UpdateStudentProfileCommand(
    string FirstName,
    string secondName,
    string thirdName,
    string LastName,
    string Mobile,
    int Grade,
    string ParentMobile
) : ICommand<Result<bool>>;
