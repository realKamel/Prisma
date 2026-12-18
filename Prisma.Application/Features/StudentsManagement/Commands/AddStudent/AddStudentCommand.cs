using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.StudentsManagement.Commands.AddStudent;

public sealed record AddStudentCommand(
    string FirstName,
    string SecondName,
    string ThirdName,
    string LastName,
    string Mobile,
    string Email,
    string Password,
    int Grade,
    string ParentMobile
) : ICommand<Result>;
