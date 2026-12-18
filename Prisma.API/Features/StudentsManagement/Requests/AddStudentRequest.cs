namespace Prisma.API.Features.StudentsManagement.Requests;

public sealed record AddStudentRequest(
    string FirstName,
    string SecondName,
    string ThirdName,
    string LastName,
    string Mobile,
    string Email,
    string Password,
    int Grade,
    string ParentMobile
);
