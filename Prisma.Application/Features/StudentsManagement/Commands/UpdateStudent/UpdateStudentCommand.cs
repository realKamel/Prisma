using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.StudentsManagement.Commands.UpdateStudent;

public sealed record UpdateStudentCommand(
    Guid StudentId,
    string FirstName,
    string SecondName,
    string ThirdName,
    string LastName,
    string Mobile,
    string Email,
    string? NewPassword,
    int Grade,
    string? ParentMobile
) : ICommand<Result>;
