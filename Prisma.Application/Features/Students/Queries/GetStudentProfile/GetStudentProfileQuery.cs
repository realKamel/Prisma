using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Students.Queries.GetStudentProfile;

public sealed record GetStudentProfileQuery : IQuery<Result<StudentProfileDto>>;

public record StudentProfileDto(
    string FirstName,
    string SecondName,
    string ThirdName,
    string LastName,
    string Mobile,
    string Email,
    int Grade,
    string ParentMobile
);
