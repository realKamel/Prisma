namespace Prisma.Application.Features.StudentsManagement.Dtos;

public sealed record StudentActivityDto(string Message, DateTimeOffset Time, string DotColor);
