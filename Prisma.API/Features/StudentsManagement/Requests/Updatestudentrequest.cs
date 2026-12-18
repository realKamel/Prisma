namespace Prisma.API.Features.StudentsManagement.Requests;

public sealed record UpdateStudentRequest(
    string FirstName,
    string SecondName,
    string ThirdName,
    string LastName,
    string Mobile,
    string Email,
    string? NewPassword,
    int Grade,
    string? ParentMobile
);
